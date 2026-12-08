using System.Globalization;
using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using PersonalDashboard.Models.Entities;

namespace PersonalDashboard.Data;

public sealed class AppDbContext : DbContext
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNameCaseInsensitive = true
    };

    private static readonly DateTime SeedTimestampUtc = new(2025, 1, 1, 0, 0, 0, DateTimeKind.Utc);

    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    public DbSet<UserProfile> UserProfiles => Set<UserProfile>();
    public DbSet<Habit> Habits => Set<Habit>();
    public DbSet<HabitLog> HabitLogs => Set<HabitLog>();
    public DbSet<DailyEntertainment> DailyEntertainments => Set<DailyEntertainment>();
    public DbSet<NewsInteraction> NewsInteractions => Set<NewsInteraction>();
    public DbSet<InterestCategory> InterestCategories => Set<InterestCategory>();
    public DbSet<TarotCard> TarotCards => Set<TarotCard>();
    public DbSet<Affirmation> Affirmations => Set<Affirmation>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        var dateOnlyConverter = new ValueConverter<DateOnly, string>(
            v => v.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture),
            v => DateOnly.ParseExact(v, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None));

        var nullableDateOnlyConverter = new ValueConverter<DateOnly?, string?>(
            v => v.HasValue ? v.Value.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture) : null,
            v => string.IsNullOrWhiteSpace(v)
                ? null
                : DateOnly.ParseExact(v, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None));

        var utcDateTimeConverter = new ValueConverter<DateTime, DateTime>(
            v => v.Kind == DateTimeKind.Utc ? v : v.ToUniversalTime(),
            v => DateTime.SpecifyKind(v, DateTimeKind.Utc));

        var nullableUtcDateTimeConverter = new ValueConverter<DateTime?, DateTime?>(
            v => v.HasValue ? (v.Value.Kind == DateTimeKind.Utc ? v.Value : v.Value.ToUniversalTime()) : null,
            v => v.HasValue ? DateTime.SpecifyKind(v.Value, DateTimeKind.Utc) : null);

        var stringListConverter = new ValueConverter<List<string>, string>(
            v => JsonSerializer.Serialize(v, JsonOptions),
            v => string.IsNullOrWhiteSpace(v)
                ? new List<string>()
                : JsonSerializer.Deserialize<List<string>>(v, JsonOptions) ?? new List<string>());

        var stringListComparer = new ValueComparer<List<string>>(
            (c1, c2) => (c1 == null && c2 == null) || (c1 != null && c2 != null && c1.SequenceEqual(c2)),
            c => c.Aggregate(0, (a, v) => HashCode.Combine(a, v.GetHashCode())),
            c => c.ToList());

        var weightsConverter = new ValueConverter<Dictionary<string, double>, string>(
            v => JsonSerializer.Serialize(v, JsonOptions),
            v => DeserializeWeights(v));

        var weightsComparer = new ValueComparer<Dictionary<string, double>>(
            (d1, d2) => CompareDictionaries(d1, d2),
            d => HashDictionary(d),
            d => new Dictionary<string, double>(d, StringComparer.OrdinalIgnoreCase));

        ConfigureUserProfile(modelBuilder, nullableDateOnlyConverter, utcDateTimeConverter, stringListConverter, stringListComparer, weightsConverter, weightsComparer);
        ConfigureHabits(modelBuilder, dateOnlyConverter, utcDateTimeConverter);
        ConfigureDailyEntertainment(modelBuilder, dateOnlyConverter, nullableUtcDateTimeConverter);
        ConfigureNewsInteractions(modelBuilder, utcDateTimeConverter);
        ConfigureCatalogs(modelBuilder);

        SeedData(modelBuilder);
    }

    private static void ConfigureUserProfile(
        ModelBuilder modelBuilder,
        ValueConverter<DateOnly?, string?> nullableDateOnlyConverter,
        ValueConverter<DateTime, DateTime> utcDateTimeConverter,
        ValueConverter<List<string>, string> stringListConverter,
        ValueComparer<List<string>> stringListComparer,
        ValueConverter<Dictionary<string, double>, string> weightsConverter,
        ValueComparer<Dictionary<string, double>> weightsComparer)
    {
        modelBuilder.Entity<UserProfile>(entity =>
        {
            entity.ToTable("UserProfiles");
            entity.HasKey(x => x.Id);

            entity.Property(x => x.DisplayName)
                .IsRequired()
                .HasMaxLength(100);

            entity.Property(x => x.BirthDate)
                .HasConversion(nullableDateOnlyConverter)
                .HasColumnType("TEXT")
                .HasMaxLength(10);

            entity.Property(x => x.ZodiacSign)
                .HasMaxLength(50);

            entity.Property(x => x.Interests)
                .HasConversion(stringListConverter)
                .Metadata.SetValueComparer(stringListComparer);

            entity.Property(x => x.Interests)
                .HasColumnName("InterestsJson")
                .HasColumnType("TEXT");

            entity.Property(x => x.CategoryWeights)
                .HasConversion(weightsConverter)
                .Metadata.SetValueComparer(weightsComparer);

            entity.Property(x => x.CategoryWeights)
                .HasColumnName("CategoryWeightsJson")
                .HasColumnType("TEXT");

            entity.Property(x => x.UpdatedAtUtc)
                .HasConversion(utcDateTimeConverter);
        });
    }

    private static void ConfigureHabits(
        ModelBuilder modelBuilder,
        ValueConverter<DateOnly, string> dateOnlyConverter,
        ValueConverter<DateTime, DateTime> utcDateTimeConverter)
    {
        modelBuilder.Entity<Habit>(entity =>
        {
            entity.ToTable("Habits");
            entity.HasKey(x => x.Id);

            entity.Property(x => x.Title)
                .IsRequired()
                .HasMaxLength(120);

            entity.Property(x => x.Description)
                .HasMaxLength(400);

            entity.Property(x => x.Icon)
                .IsRequired()
                .HasMaxLength(20);

            entity.Property(x => x.Color)
                .IsRequired()
                .HasMaxLength(20);

            entity.Property(x => x.CreatedAtUtc)
                .HasConversion(utcDateTimeConverter);

            entity.HasIndex(x => x.IsActive);
        });

        modelBuilder.Entity<HabitLog>(entity =>
        {
            entity.ToTable("HabitLogs");
            entity.HasKey(x => x.Id);

            entity.Property(x => x.Date)
                .HasConversion(dateOnlyConverter)
                .HasColumnType("TEXT")
                .HasMaxLength(10)
                .IsRequired();

            entity.Property(x => x.CompletedAtUtc)
                .HasConversion(utcDateTimeConverter);

            entity.HasOne(x => x.Habit)
                .WithMany(h => h.Logs)
                .HasForeignKey(x => x.HabitId)
                .OnDelete(DeleteBehavior.Cascade);

            // Гарантируем невозможность дублирования отметки одной привычки за один день
            entity.HasIndex(x => new { x.HabitId, x.Date })
                .IsUnique();

            // Индекс для быстрого рендеринга календаря за месяц/дату
            entity.HasIndex(x => x.Date);
        });
    }

    private static void ConfigureDailyEntertainment(
        ModelBuilder modelBuilder,
        ValueConverter<DateOnly, string> dateOnlyConverter,
        ValueConverter<DateTime?, DateTime?> nullableUtcDateTimeConverter)
    {
        modelBuilder.Entity<DailyEntertainment>(entity =>
        {
            entity.ToTable("DailyEntertainments");
            entity.HasKey(x => x.Id);

            entity.Property(x => x.Date)
                .HasConversion(dateOnlyConverter)
                .HasColumnType("TEXT")
                .HasMaxLength(10)
                .IsRequired();

            entity.HasIndex(x => x.Date)
                .IsUnique();

            entity.Property(x => x.TarotDrawnAtUtc).HasConversion(nullableUtcDateTimeConverter);
            entity.Property(x => x.LastManualResetAtUtc).HasConversion(nullableUtcDateTimeConverter);
            entity.Property(x => x.DiceRolledAtUtc).HasConversion(nullableUtcDateTimeConverter);

            entity.HasOne(x => x.TarotCard)
                .WithMany()
                .HasForeignKey(x => x.TarotCardId)
                .OnDelete(DeleteBehavior.SetNull);
        });
    }

    private static void ConfigureNewsInteractions(
        ModelBuilder modelBuilder,
        ValueConverter<DateTime, DateTime> utcDateTimeConverter)
    {
        modelBuilder.Entity<NewsInteraction>(entity =>
        {
            entity.ToTable("NewsInteractions");
            entity.HasKey(x => x.Id);

            entity.Property(x => x.ArticleUrl)
                .IsRequired()
                .HasMaxLength(2048);

            entity.Property(x => x.ArticleHash)
                .IsRequired()
                .HasMaxLength(64);

            entity.Property(x => x.ArticleTitle)
                .HasMaxLength(300);

            entity.Property(x => x.Category)
                .IsRequired()
                .HasMaxLength(60);

            entity.Property(x => x.FeedbackType)
                .HasConversion<string>()
                .HasMaxLength(20)
                .IsRequired();

            entity.Property(x => x.InteractedAtUtc)
                .HasConversion(utcDateTimeConverter);

            entity.HasIndex(x => x.ArticleHash)
                .IsUnique();

            entity.HasIndex(x => new { x.Category, x.FeedbackType });
            entity.HasIndex(x => x.InteractedAtUtc);
        });
    }

    private static void ConfigureCatalogs(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<InterestCategory>(entity =>
        {
            entity.ToTable("InterestCategories");
            entity.HasKey(x => x.Id);
            entity.HasIndex(x => x.Code).IsUnique();
        });

        modelBuilder.Entity<TarotCard>(entity =>
        {
            entity.ToTable("TarotCards");
            entity.HasKey(x => x.Id);
            entity.HasIndex(x => x.ArcanaNumber).IsUnique();
        });

        modelBuilder.Entity<Affirmation>(entity =>
        {
            entity.ToTable("Affirmations");
            entity.HasKey(x => x.Id);
        });
    }

    private static void SeedData(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<UserProfile>().HasData(new UserProfile
        {
            Id = 1,
            DisplayName = "Пользователь",
            BirthDate = null,
            AgeYears = null,
            ZodiacSign = null,
            Interests = new List<string>(),
            CategoryWeights = new Dictionary<string, double>(),
            UpdatedAtUtc = SeedTimestampUtc
        });

        modelBuilder.Entity<InterestCategory>().HasData(
            new InterestCategory { Id = 1, Code = "IT", DisplayName = "IT и разработка", Icon = "💻", DefaultWeight = 1.0 },
            new InterestCategory { Id = 2, Code = "Tech", DisplayName = "Технологии и гаджеты", Icon = "🚀", DefaultWeight = 1.0 },
            new InterestCategory { Id = 3, Code = "Science", DisplayName = "Наука и космос", Icon = "🔬", DefaultWeight = 1.0 },
            new InterestCategory { Id = 4, Code = "World", DisplayName = "Мир и события", Icon = "🌍", DefaultWeight = 1.0 },
            new InterestCategory { Id = 5, Code = "Business", DisplayName = "Бизнес и финансы", Icon = "📈", DefaultWeight = 1.0 },
            new InterestCategory { Id = 6, Code = "Design", DisplayName = "Дизайн и UX", Icon = "🎨", DefaultWeight = 1.0 }
        );

        modelBuilder.Entity<TarotCard>().HasData(
            new TarotCard { Id = 1, ArcanaNumber = 0, Name = "Шут", Symbol = "🌬️", Keywords = "Новое начало, свобода, спонтанность", Meaning = "День открывает чистую страницу. Отличный момент сделать шаг в неизведанное без лишних страхов.", Advice = "Позвольте себе любопытство новичка и не бойтесь экспериментировать." },
            new TarotCard { Id = 2, ArcanaNumber = 1, Name = "Маг", Symbol = "🪄", Keywords = "Воля, мастерство, инициатива", Meaning = "У вас уже есть все необходимые ресурсы и навыки для реализации задуманного.", Advice = "Переходите от планирования к активным действиям прямо сейчас." },
            new TarotCard { Id = 3, ArcanaNumber = 2, Name = "Верховная Жрица", Symbol = "🌙", Keywords = "Интуиция, знание, тишина", Meaning = "Ответы скрыты глубже поверхностных фактов. Стоит прислушаться к внутреннему чутью.", Advice = "Не торопите события — наблюдайте и собирайте контекст." },
            new TarotCard { Id = 4, ArcanaNumber = 3, Name = "Императрица", Symbol = "🌿", Keywords = "Созидание, изобилие, комфорт", Meaning = "Благоприятный период для творчества, заботы о себе и развития проектов.", Advice = "Вложите внимание в то, что приносит вам радость и долгосрочные плоды." },
            new TarotCard { Id = 5, ArcanaNumber = 4, Name = "Император", Symbol = "🏛️", Keywords = "Структура, порядок, дисциплина", Meaning = "Системный подход и четкие границы принесут сегодня лучший результат.", Advice = "Разбейте большую задачу на конкретные шаги и придерживайтесь плана." },
            new TarotCard { Id = 6, ArcanaNumber = 5, Name = "Иерофант", Symbol = "📜", Keywords = "Опыт, обучение, принципы", Meaning = "Время обратиться к проверенным методам, менторству или глубокому обучению.", Advice = "Изучите первоисточники и не пренебрегайте фундаментальными правилами." },
            new TarotCard { Id = 7, ArcanaNumber = 6, Name = "Влюбленные", Symbol = "💞", Keywords = "Выбор, гармония, ценности", Meaning = "Предстоит важный выбор, в котором нужно согласовать разум и личные ценности.", Advice = "Выбирайте то, что откликается искренне, а не из чувства долга." },
            new TarotCard { Id = 8, ArcanaNumber = 7, Name = "Колесница", Symbol = "⚡", Keywords = "Прорыв, фокус, движение", Meaning = "Мощный импульс для преодоления препятствий и ускорения прогресса.", Advice = "Держите вожжи крепко: сфокусируйтесь на одной главной цели." },
            new TarotCard { Id = 9, ArcanaNumber = 8, Name = "Сила", Symbol = "🦁", Keywords = "Стойкость, мягкая уверенность, самообладание", Meaning = "Внутреннее спокойствие сегодня сильнее любого внешнего давления.", Advice = "Действуйте терпеливо и мягко, но сохраняйте твердость намерений." },
            new TarotCard { Id = 10, ArcanaNumber = 9, Name = "Отшельник", Symbol = "🏮", Keywords = "Рефлексия, фокус, уединение", Meaning = "Полезно снизить информационный шум и навести порядок в собственных мыслях.", Advice = "Выделите время на глубокую концентрацию без отвлечений." },
            new TarotCard { Id = 11, ArcanaNumber = 10, Name = "Колесо Фортуны", Symbol = "🎡", Keywords = "Поворот, шанс, цикличность", Meaning = "Обстоятельства меняются — будьте готовы поймать удачное стечение событий.", Advice = "Сохраняйте гибкость и быстро адаптируйтесь к новым вводным." },
            new TarotCard { Id = 12, ArcanaNumber = 11, Name = "Справедливость", Symbol = "⚖️", Keywords = "Баланс, объективность, решение", Meaning = "День требует честной оценки фактов и взвешенных, прозрачных решений.", Advice = "Уберите лишние эмоции и посмотрите на ситуацию со стороны." },
            new TarotCard { Id = 13, ArcanaNumber = 12, Name = "Повешенный", Symbol = "🔄", Keywords = "Новый взгляд, пауза, переосмысление", Meaning = "Если привычный путь забуксовал, попробуйте взглянуть на задачу под другим углом.", Advice = "Иногда осознанная пауза экономит недели лишней суеты." },
            new TarotCard { Id = 14, ArcanaNumber = 13, Name = "Смерть (Трансформация)", Symbol = "🦋", Keywords = "Обновление, завершение этапа, рост", Meaning = "Старые привычки или подходы отжили свое, освобождая место для нового.", Advice = "Отпустите то, что больше не работает, и смело переходите к следующему этапу." },
            new TarotCard { Id = 15, ArcanaNumber = 14, Name = "Умеренность", Symbol = "🌊", Keywords = "Гармония, ритм, синтез", Meaning = "Устойчивый темп важнее рывков. Ищите золотую середину между работой и отдыхом.", Advice = "Соблюдайте баланс и избегайте крайностей." },
            new TarotCard { Id = 16, ArcanaNumber = 15, Name = "Дьявол (Искушение)", Symbol = "🔗", Keywords = "Амбиции, привязанности, проверка границ", Meaning = "Обратите внимание на то, что забирает ваше внимание или вызывает зависимость.", Advice = "Осознайте свои триггеры и верните себе контроль над приоритетами." },
            new TarotCard { Id = 17, ArcanaNumber = 16, Name = "Башня", Symbol = "🌩️", Keywords = "Озарение, разрушение иллюзий, ясность", Meaning = "Внезапное понимание сути поможет избавиться от ложных ожиданий.", Advice = "Не держитесь за хрупкие конструкции — стройте на надежном фундаменте." },
            new TarotCard { Id = 18, ArcanaNumber = 17, Name = "Звезда", Symbol = "⭐", Keywords = "Вдохновение, надежда, ориентир", Meaning = "Светлый период ясности и веры в выбранное направление.", Advice = "Держите перед глазами долгосрочную цель и доверяйте процессу." },
            new TarotCard { Id = 19, ArcanaNumber = 18, Name = "Луна", Symbol = "🌒", Keywords = "Подсознание, туман, воображение", Meaning = "Не все сегодня выглядит таким, каким является на самом деле. Проверяйте факты.", Advice = "Отложите судьбоносные решения до прояснения деталей." },
            new TarotCard { Id = 20, ArcanaNumber = 19, Name = "Солнце", Symbol = "☀️", Keywords = "Энергия, успех, ясность", Meaning = "Прекрасный день для видимых результатов, общения и искренней радости.", Advice = "Делитесь идеями открыто — ваша энергия притягивает союзников." },
            new TarotCard { Id = 21, ArcanaNumber = 20, Name = "Суд (Пробуждение)", Symbol = "🎺", Keywords = "Призвание, итоги, обновление", Meaning = "Время оценить пройденный путь и ответить на важный внутренний вызов.", Advice = "Сделайте выводы из прошлого опыта и смело двигайтесь дальше." },
            new TarotCard { Id = 22, ArcanaNumber = 21, Name = "Мир", Symbol = "🌐", Keywords = "Завершенность, триумф, целостность", Meaning = "Цикл успешно завершается, принося чувство удовлетворения и готовность к новым горизонтам.", Advice = "Отпразднуйте свои достижения перед тем, как ставить следующую цель." }
        );

        modelBuilder.Entity<Affirmation>().HasData(
            new Affirmation { Id = 1, FocusArea = "Фокус", Text = "Я направляю свою энергию на то, что действительно имеет значение сегодня." },
            new Affirmation { Id = 2, FocusArea = "Рост", Text = "Маленькие ежедневные шаги неизбежно приводят меня к большим результатам." },
            new Affirmation { Id = 3, FocusArea = "Спокойствие", Text = "Я сохраняю ясность ума и спокойствие в любой ситуации." },
            new Affirmation { Id = 4, FocusArea = "Уверенность", Text = "У меня достаточно опыта и гибкости, чтобы решить любую задачу дня." },
            new Affirmation { Id = 5, FocusArea = "Дисциплина", Text = "Мои привычки работают на мое будущее, даже когда мотивация колеблется." },
            new Affirmation { Id = 6, FocusArea = "Творчество", Text = "Я открыт новым идеям и нахожу нестандартные решения легко и с интересом." },
            new Affirmation { Id = 7, FocusArea = "Баланс", Text = "Я ценю свое время: работаю с полной отдачей и отдыхаю без чувства вины." },
            new Affirmation { Id = 8, FocusArea = "Обучение", Text = "Каждая сложная задача — это тренажер для моего мастерства." },
            new Affirmation { Id = 9, FocusArea = "Решительность", Text = "Сделанное сегодня лучше, чем идеальное завтра — я действую смело." },
            new Affirmation { Id = 10, FocusArea = "Осознанность", Text = "Я управляю своим вниманием и не отдаю его информационному шуму." },
            new Affirmation { Id = 11, FocusArea = "Энергия", Text = "Я забочусь о своем теле и разуме, наполняя день качественной энергией." },
            new Affirmation { Id = 12, FocusArea = "Стойкость", Text = "Трудности — это временный контекст, а не преграда для моего движения вперед." },
            new Affirmation { Id = 13, FocusArea = "Прогресс", Text = "Я сравниваю себя только с собой вчерашним и отмечаю свой реальный рост." },
            new Affirmation { Id = 14, FocusArea = "Гармония", Text = "Я выбираю конструктивный диалог и доброжелательность к себе и окружающим." },
            new Affirmation { Id = 15, FocusArea = "Ясность", Text = "Мои приоритеты выстроены четко, и я спокойно двигаюсь шаг за шагом." },
            new Affirmation { Id = 16, FocusArea = "Адаптивность", Text = "Изменения приносят новые возможности, и я умею их замечать." },
            new Affirmation { Id = 17, FocusArea = "Мастерство", Text = "Я довожу важные дела до завершенности с вниманием к деталям." },
            new Affirmation { Id = 18, FocusArea = "Благодарность", Text = "Я замечаю хорошие события каждого дня и опираюсь на них." },
            new Affirmation { Id = 19, FocusArea = "Лидерство", Text = "Я беру ответственность за свои решения и создаю порядок вокруг себя." },
            new Affirmation { Id = 20, FocusArea = "Оптимизм", Text = "Сегодняшний день несет ценный опыт, полезные встречи и поводы для улыбки." }
        );
    }

    private static Dictionary<string, double> DeserializeWeights(string? json)
    {
        if (string.IsNullOrWhiteSpace(json))
        {
            return new Dictionary<string, double>(StringComparer.OrdinalIgnoreCase);
        }

        var parsed = JsonSerializer.Deserialize<Dictionary<string, double>>(json, JsonOptions);
        return parsed is null
            ? new Dictionary<string, double>(StringComparer.OrdinalIgnoreCase)
            : new Dictionary<string, double>(parsed, StringComparer.OrdinalIgnoreCase);
    }

    private static bool CompareDictionaries(Dictionary<string, double>? d1, Dictionary<string, double>? d2)
    {
        if (ReferenceEquals(d1, d2)) return true;
        if (d1 is null || d2 is null || d1.Count != d2.Count) return false;

        foreach (var kvp in d1)
        {
            if (!d2.TryGetValue(kvp.Key, out var value) || Math.Abs(kvp.Value - value) > 1e-9)
            {
                return false;
            }
        }

        return true;
    }

    private static int HashDictionary(Dictionary<string, double> dict)
    {
        var hash = new HashCode();
        foreach (var kvp in dict.OrderBy(x => x.Key, StringComparer.OrdinalIgnoreCase))
        {
            hash.Add(kvp.Key, StringComparer.OrdinalIgnoreCase);
            hash.Add(kvp.Value);
        }

        return hash.ToHashCode();
    }
}