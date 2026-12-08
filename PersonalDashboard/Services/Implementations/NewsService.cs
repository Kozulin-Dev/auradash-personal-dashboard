using System.Globalization;
using System.Net;
using System.Security.Cryptography;
using System.ServiceModel.Syndication;
using System.Text;
using System.Text.RegularExpressions;
using System.Xml;
using System.Xml.Linq;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using PersonalDashboard.Data;
using PersonalDashboard.Models.Dtos;
using PersonalDashboard.Models.Entities;
using PersonalDashboard.Services.Interfaces;

namespace PersonalDashboard.Services.Implementations;

public sealed class NewsService : INewsService
{
    private const string FreshCacheKey = "rss_raw_articles_fresh";
    private const string StaleBackupCacheKey = "rss_raw_articles_stale_backup";
    private static readonly TimeSpan FreshCacheDuration = TimeSpan.FromMinutes(20);
    private static readonly TimeSpan StaleBackupDuration = TimeSpan.FromHours(24);

    private static readonly Regex HtmlTagRegex = new("<[^>]*>", RegexOptions.Compiled);
    private static readonly Regex MultiWhitespaceRegex = new(@"\s+", RegexOptions.Compiled);

    private static readonly IReadOnlyList<RssFeedSource> FeedSources =
    [
        new("IT", "Хабр", "https://habr.com/ru/rss/articles/?fl=ru"),
        new("Tech", "3DNews", "https://3dnews.ru/news/rss/"),
        new("Science", "N+1", "https://nplus1.ru/rss"),
        new("Business", "Ведомости", "https://www.vedomosti.ru/rss/news"),
        new("World", "Lenta.ru", "https://lenta.ru/rss/news"),
        new("Design", "Хабр Дизайн", "https://habr.com/ru/rss/flows/design/articles/?fl=ru")
    ];

    private readonly AppDbContext _dbContext;
    private readonly IHttpClientFactory _httpClientFactory;
    private readonly IMemoryCache _cache;
    private readonly ILogger<NewsService> _logger;

    public NewsService(
        AppDbContext dbContext,
        IHttpClientFactory httpClientFactory,
        IMemoryCache cache,
        ILogger<NewsService> logger)
    {
        _dbContext = dbContext;
        _httpClientFactory = httpClientFactory;
        _cache = cache;
        _logger = logger;
    }

    public async Task<NewsFeedResponseDto> GetPersonalizedFeedAsync(
        bool forceRefresh = false,
        CancellationToken ct = default)
    {
        var (rawArticles, isFromCache, isDegraded, failedSources, fetchedAtUtc, statusMessage) =
            await GetRawArticlesAsync(forceRefresh, ct);

        var profile = await _dbContext.UserProfiles.AsNoTracking().FirstOrDefaultAsync(x => x.Id == 1, ct);
        var categories = await _dbContext.InterestCategories.AsNoTracking().ToListAsync(ct);
        var interactions = await _dbContext.NewsInteractions.AsNoTracking().ToListAsync(ct);

        var categoryDisplayMap = categories.ToDictionary(
            c => c.Code,
            c => c.DisplayName,
            StringComparer.OrdinalIgnoreCase);

        var userInterests = profile?.Interests ?? new List<string>();
        var effectiveWeights = BuildEffectiveWeights(categories, userInterests, profile?.CategoryWeights, interactions);

        var interactionByHash = interactions.ToDictionary(x => x.ArticleHash, x => x.FeedbackType);

        var nowUtc = DateTime.UtcNow;
        var scoredItems = new List<NewsItemDto>(rawArticles.Count);

        foreach (var raw in rawArticles)
        {
            double categoryWeight = effectiveWeights.TryGetValue(raw.Category, out var w) ? w : 1.0;

            double ageHours = Math.Max(0, (nowUtc - raw.PublishedAtUtc).TotalHours);
            double freshnessBonus = Math.Round(Math.Max(0, 0.35 - (ageHours * 0.01)), 2);

            interactionByHash.TryGetValue(raw.ArticleHash, out var articleFeedback);
            NewsFeedbackType? nullableFeedback = interactionByHash.ContainsKey(raw.ArticleHash)
                ? articleFeedback
                : null;

            double directFeedbackBonus = nullableFeedback switch
            {
                NewsFeedbackType.Like => 0.5,
                NewsFeedbackType.Dislike => -2.0,
                _ => 0.0
            };

            double totalScore = Math.Round(categoryWeight + freshnessBonus + directFeedbackBonus, 2);

            bool isExplicitInterest = userInterests.Contains(raw.Category, StringComparer.OrdinalIgnoreCase);
            int likesInCat = interactions.Count(x =>
                x.Category.Equals(raw.Category, StringComparison.OrdinalIgnoreCase) &&
                x.FeedbackType == NewsFeedbackType.Like);
            int dislikesInCat = interactions.Count(x =>
                x.Category.Equals(raw.Category, StringComparison.OrdinalIgnoreCase) &&
                x.FeedbackType == NewsFeedbackType.Dislike);

            int percentDelta = (int)Math.Round((categoryWeight - 1.0) * 100);
            string displayName = categoryDisplayMap.TryGetValue(raw.Category, out var dn) ? dn : raw.Category;

            string explainReason = BuildExplainReason(
                displayName,
                categoryWeight,
                percentDelta,
                isExplicitInterest,
                likesInCat,
                dislikesInCat);

            var details = new NewsExplainDetailsDto(
                categoryWeight,
                percentDelta,
                isExplicitInterest,
                likesInCat,
                dislikesInCat,
                freshnessBonus);

            scoredItems.Add(new NewsItemDto(
                raw.ArticleHash,
                raw.Title,
                raw.Summary,
                raw.Url,
                raw.SourceName,
                raw.Category,
                displayName,
                raw.PublishedAtUtc,
                totalScore,
                explainReason,
                details,
                nullableFeedback));
        }

        var orderedItems = scoredItems
            .OrderByDescending(i => i.RelevanceScore)
            .ThenByDescending(i => i.PublishedAtUtc)
            .Take(30)
            .ToList();

        return new NewsFeedResponseDto(
            orderedItems,
            isDegraded,
            isFromCache,
            statusMessage,
            failedSources,
            fetchedAtUtc,
            effectiveWeights);
    }

    public async Task<NewsFeedbackResultDto> RecordFeedbackAsync(
        NewsFeedbackDto dto,
        CancellationToken ct = default)
    {
        var categories = await _dbContext.InterestCategories.AsNoTracking().ToListAsync(ct);
        var canonicalCategory = categories
            .FirstOrDefault(c => c.Code.Equals(dto.Category.Trim(), StringComparison.OrdinalIgnoreCase))
            ?.Code ?? dto.Category.Trim();

        string normalizedUrl = dto.ArticleUrl.Trim();
        string hash = ComputeSha256(normalizedUrl);

        var existing = await _dbContext.NewsInteractions
            .FirstOrDefaultAsync(x => x.ArticleHash == hash, ct);

        if (existing is null)
        {
            _dbContext.NewsInteractions.Add(new NewsInteraction
            {
                ArticleUrl = normalizedUrl,
                ArticleHash = hash,
                ArticleTitle = dto.ArticleTitle.Trim(),
                Category = canonicalCategory,
                FeedbackType = dto.FeedbackType,
                InteractedAtUtc = DateTime.UtcNow
            });
        }
        else
        {
            existing.FeedbackType = dto.FeedbackType;
            existing.Category = canonicalCategory;
            existing.ArticleTitle = string.IsNullOrWhiteSpace(dto.ArticleTitle)
                ? existing.ArticleTitle
                : dto.ArticleTitle.Trim();
            existing.InteractedAtUtc = DateTime.UtcNow;
        }

        await _dbContext.SaveChangesAsync(ct);

        var profile = await _dbContext.UserProfiles.FirstOrDefaultAsync(x => x.Id == 1, ct);
        if (profile is null)
        {
            profile = new UserProfile { Id = 1, DisplayName = "Пользователь" };
            _dbContext.UserProfiles.Add(profile);
        }

        var allInteractions = await _dbContext.NewsInteractions.AsNoTracking().ToListAsync(ct);
        var updatedWeights = BuildEffectiveWeights(categories, profile.Interests, null, allInteractions);

        profile.CategoryWeights = updatedWeights;
        profile.UpdatedAtUtc = DateTime.UtcNow;
        await _dbContext.SaveChangesAsync(ct);

        double newWeight = updatedWeights.TryGetValue(canonicalCategory, out var w) ? w : 1.0;
        string actionLabel = dto.FeedbackType == NewsFeedbackType.Like
            ? "Интересно (+0.3 к весу)"
            : "Не интересно (-0.4 к весу)";

        return new NewsFeedbackResultDto(
            hash,
            canonicalCategory,
            dto.FeedbackType,
            newWeight,
            updatedWeights,
            $"Учтено: {actionLabel} для категории «{canonicalCategory}»");
    }

    public async Task<Dictionary<string, double>> ResetAdaptationAsync(CancellationToken ct = default)
    {
        var allInteractions = await _dbContext.NewsInteractions.ToListAsync(ct);
        if (allInteractions.Count > 0)
        {
            _dbContext.NewsInteractions.RemoveRange(allInteractions);
        }

        var categories = await _dbContext.InterestCategories.AsNoTracking().ToListAsync(ct);
        var profile = await _dbContext.UserProfiles.FirstOrDefaultAsync(x => x.Id == 1, ct);

        var resetWeights = new Dictionary<string, double>(StringComparer.OrdinalIgnoreCase);
        var userInterests = profile?.Interests ?? new List<string>();

        foreach (var cat in categories)
        {
            bool isSelected = userInterests.Contains(cat.Code, StringComparer.OrdinalIgnoreCase);
            resetWeights[cat.Code] = isSelected ? ProfileService.SelectedInterestBaseWeight : cat.DefaultWeight;
        }

        if (profile is not null)
        {
            profile.CategoryWeights = resetWeights;
            profile.UpdatedAtUtc = DateTime.UtcNow;
        }

        await _dbContext.SaveChangesAsync(ct);
        return resetWeights;
    }

    private async Task<CachedFeedPayload> GetRawArticlesAsync(bool forceRefresh, CancellationToken ct)
    {
        if (!forceRefresh && _cache.TryGetValue(FreshCacheKey, out CachedFeedPayload? freshCached) && freshCached is not null)
        {
            return freshCached with { IsFromCache = true };
        }

        var fetchTasks = FeedSources.Select(source => FetchSingleFeedAsync(source, ct)).ToArray();
        var results = await Task.WhenAll(fetchTasks);

        var articles = new List<RawNewsArticle>();
        var failedSources = new List<string>();

        foreach (var result in results)
        {
            if (result.Succeeded)
            {
                articles.AddRange(result.Articles);
            }
            else
            {
                failedSources.Add(result.SourceName);
            }
        }

        var now = DateTime.UtcNow;

        // Если ни один источник не ответил — Graceful Degradation через резервный кеш
        if (articles.Count == 0 && failedSources.Count == FeedSources.Count)
        {
            if (_cache.TryGetValue(StaleBackupCacheKey, out CachedFeedPayload? backup) && backup is not null)
            {
                return backup with
                {
                    IsFromCache = true,
                    IsDegraded = true,
                    FailedSources = failedSources,
                    StatusMessage = "Внешние RSS-источники временно недоступны. Показана сохраненная подборка."
                };
            }

            return new CachedFeedPayload(
                new List<RawNewsArticle>(),
                IsFromCache: false,
                IsDegraded: true,
                failedSources,
                now,
                "Не удалось загрузить новости: проверьте подключение к интернету и повторите попытку.");
        }

        // Убираем возможные дубликаты по хешу ссылки
        var deduplicated = articles
            .GroupBy(a => a.ArticleHash)
            .Select(g => g.First())
            .ToList();

        bool isPartialDegradation = failedSources.Count > 0;
        string? statusMessage = isPartialDegradation
            ? $"Часть источников временно не отвечает ({string.Join(", ", failedSources)}). Показаны доступные новости."
            : null;

        var payload = new CachedFeedPayload(
            deduplicated,
            IsFromCache: false,
            IsDegraded: isPartialDegradation,
            failedSources,
            now,
            statusMessage);

        _cache.Set(FreshCacheKey, payload, FreshCacheDuration);
        _cache.Set(StaleBackupCacheKey, payload, StaleBackupDuration);

        return payload;
    }

    private async Task<FeedFetchResult> FetchSingleFeedAsync(RssFeedSource source, CancellationToken ct)
    {
        try
        {
            var client = _httpClientFactory.CreateClient("RssClient");
            using var response = await client.GetAsync(source.Url, ct);
            if (!response.IsSuccessStatusCode)
            {
                _logger.LogWarning("RSS источник {Source} вернул HTTP {StatusCode}", source.SourceName, (int)response.StatusCode);
                return new FeedFetchResult(source.SourceName, false, []);
            }

            string xmlContent = await response.Content.ReadAsStringAsync(ct);
            if (string.IsNullOrWhiteSpace(xmlContent))
            {
                return new FeedFetchResult(source.SourceName, false, []);
            }

            var parsed = ParseFeedXml(xmlContent, source);
            return new FeedFetchResult(source.SourceName, true, parsed);
        }
        catch (OperationCanceledException) when (ct.IsCancellationRequested)
        {
            throw;
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Ошибка загрузки или парсинга RSS источника {Source}", source.SourceName);
            return new FeedFetchResult(source.SourceName, false, []);
        }
    }

    private List<RawNewsArticle> ParseFeedXml(string xmlContent, RssFeedSource source)
    {
        var settings = new XmlReaderSettings
        {
            DtdProcessing = DtdProcessing.Ignore,
            IgnoreComments = true,
            IgnoreWhitespace = true
        };

        try
        {
            using var stringReader = new StringReader(xmlContent.TrimStart('\uFEFF', ' ', '\t', '\r', '\n'));
            using var xmlReader = XmlReader.Create(stringReader, settings);
            var feed = SyndicationFeed.Load(xmlReader);

            var items = new List<RawNewsArticle>();
            foreach (var item in feed.Items.Take(10))
            {
                string title = CleanText(item.Title?.Text);
                string? url = item.Links.FirstOrDefault(l => l.RelationshipType == "alternate")?.Uri?.ToString()
                              ?? item.Links.FirstOrDefault()?.Uri?.ToString()
                              ?? item.Id;

                if (string.IsNullOrWhiteSpace(title) || string.IsNullOrWhiteSpace(url) || !Uri.IsWellFormedUriString(url, UriKind.Absolute))
                {
                    continue;
                }

                string rawSummary = item.Summary?.Text
                                    ?? (item.Content is TextSyndicationContent textContent ? textContent.Text : string.Empty);

                string summary = Truncate(CleanText(rawSummary), 220);

                DateTime publishedUtc = item.PublishDate != DateTimeOffset.MinValue
                    ? item.PublishDate.UtcDateTime
                    : (item.LastUpdatedTime != DateTimeOffset.MinValue ? item.LastUpdatedTime.UtcDateTime : DateTime.UtcNow);

                items.Add(new RawNewsArticle(
                    ComputeSha256(url),
                    title,
                    summary,
                    url,
                    source.SourceName,
                    source.CategoryCode,
                    publishedUtc));
            }

            return items;
        }
        catch (Exception ex)
        {
            // Fallback через XDocument для лент с нестандартными датами в отдельных тегах <item>
            _logger.LogDebug(ex, "SyndicationFeed не смог распарсить {Source}, переключаемся на XDocument fallback", source.SourceName);
            return ParseWithXDocumentFallback(xmlContent, source);
        }
    }

    private static List<RawNewsArticle> ParseWithXDocumentFallback(string xmlContent, RssFeedSource source)
    {
        var doc = XDocument.Parse(xmlContent.TrimStart('\uFEFF', ' ', '\t', '\r', '\n'));
        var items = new List<RawNewsArticle>();

        foreach (var itemEl in doc.Descendants().Where(e => e.Name.LocalName == "item").Take(10))
        {
            string title = CleanText(itemEl.Elements().FirstOrDefault(e => e.Name.LocalName == "title")?.Value);
            string link = itemEl.Elements().FirstOrDefault(e => e.Name.LocalName == "link")?.Value?.Trim() ?? string.Empty;
            string desc = CleanText(itemEl.Elements().FirstOrDefault(e => e.Name.LocalName == "description")?.Value);
            string pubDateStr = itemEl.Elements().FirstOrDefault(e => e.Name.LocalName == "pubDate")?.Value ?? string.Empty;

            if (string.IsNullOrWhiteSpace(title) || !Uri.IsWellFormedUriString(link, UriKind.Absolute))
            {
                continue;
            }

            DateTime publishedUtc = DateTimeOffset.TryParse(pubDateStr, CultureInfo.InvariantCulture, DateTimeStyles.AllowWhiteSpaces, out var dto)
                ? dto.UtcDateTime
                : DateTime.UtcNow;

            items.Add(new RawNewsArticle(
                ComputeSha256(link),
                title,
                Truncate(desc, 220),
                link,
                source.SourceName,
                source.CategoryCode,
                publishedUtc));
        }

        return items;
    }

    private static Dictionary<string, double> BuildEffectiveWeights(
        List<InterestCategory> categories,
        List<string> userInterests,
        Dictionary<string, double>? storedWeights,
        List<NewsInteraction> interactions)
    {
        var result = new Dictionary<string, double>(StringComparer.OrdinalIgnoreCase);

        foreach (var category in categories)
        {
            bool isSelected = userInterests.Contains(category.Code, StringComparer.OrdinalIgnoreCase);
            double baseWeight = isSelected ? ProfileService.SelectedInterestBaseWeight : category.DefaultWeight;

            int likes = interactions.Count(x =>
                x.Category.Equals(category.Code, StringComparison.OrdinalIgnoreCase) &&
                x.FeedbackType == NewsFeedbackType.Like);

            int dislikes = interactions.Count(x =>
                x.Category.Equals(category.Code, StringComparison.OrdinalIgnoreCase) &&
                x.FeedbackType == NewsFeedbackType.Dislike);

            double computed = Math.Clamp(
                Math.Round(baseWeight + (likes * ProfileService.LikeDelta) - (dislikes * ProfileService.DislikeDelta), 2),
                ProfileService.MinWeight,
                ProfileService.MaxWeight);

            if (interactions.Count == 0 && storedWeights is not null && storedWeights.TryGetValue(category.Code, out var stored))
            {
                result[category.Code] = stored;
            }
            else
            {
                result[category.Code] = computed;
            }
        }

        return result;
    }

    private static string BuildExplainReason(
        string categoryDisplayName,
        double weight,
        int percentDelta,
        bool isExplicitInterest,
        int likesInCategory,
        int dislikesInCategory)
    {
        string deltaText = percentDelta switch
        {
            > 0 => $"+{percentDelta}%",
            < 0 => $"{percentDelta}%",
            _ => "базовый"
        };

        if (isExplicitInterest && likesInCategory > 0)
        {
            return $"Высокий вес интереса «{categoryDisplayName}» ({deltaText}), отмечено похожих: {likesInCategory}";
        }

        if (isExplicitInterest)
        {
            return $"Ваш выбранный интерес: «{categoryDisplayName}» (вес: {weight:F1}, {deltaText})";
        }

        if (likesInCategory > 0)
        {
            return $"Повышенный вес «{categoryDisplayName}» ({deltaText}), позитивных оценок: {likesInCategory}";
        }

        if (dislikesInCategory > 0)
        {
            return $"Сниженный приоритет «{categoryDisplayName}» ({deltaText}), дизлайков: {dislikesInCategory}";
        }

        return $"Базовая подборка по теме «{categoryDisplayName}» (вес: {weight:F1})";
    }

    private static string CleanText(string? raw)
    {
        if (string.IsNullOrWhiteSpace(raw)) return string.Empty;
        string withoutHtml = HtmlTagRegex.Replace(raw, " ");
        string decoded = WebUtility.HtmlDecode(withoutHtml);
        return MultiWhitespaceRegex.Replace(decoded, " ").Trim();
    }

    private static string Truncate(string text, int maxLength)
    {
        if (string.IsNullOrEmpty(text) || text.Length <= maxLength) return text;
        return string.Concat(text.AsSpan(0, maxLength - 3).TrimEnd(), "...");
    }

    private static string ComputeSha256(string input)
    {
        byte[] bytes = SHA256.HashData(Encoding.UTF8.GetBytes(input));
        return Convert.ToHexString(bytes);
    }

    private sealed record RssFeedSource(string CategoryCode, string SourceName, string Url);

    private sealed record RawNewsArticle(
        string ArticleHash,
        string Title,
        string Summary,
        string Url,
        string SourceName,
        string Category,
        DateTime PublishedAtUtc);

    private sealed record FeedFetchResult(
        string SourceName,
        bool Succeeded,
        List<RawNewsArticle> Articles);

    private sealed record CachedFeedPayload(
        List<RawNewsArticle> Articles,
        bool IsFromCache,
        bool IsDegraded,
        List<string> FailedSources,
        DateTime FetchedAtUtc,
        string? StatusMessage);
}