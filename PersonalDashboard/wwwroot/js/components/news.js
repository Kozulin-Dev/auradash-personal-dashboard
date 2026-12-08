import { api } from '../api/client.js';
import { formatRelativeTime, store } from '../state/store.js';
import {
    escapeHtml,
    openModal,
    refreshIcons,
    sanitizeHttpUrl,
    showToast
} from './toasts.js';

let newsAbortController = null;
let adaptationResetCallback = null;
const expandedExplainSet = new Set();

export function initNewsModule({ onAdaptationReset } = {}) {
    adaptationResetCallback = onAdaptationReset || null;

    store.subscribe('newsFeed', renderNewsFeed);

    const refreshBtn = document.getElementById('btn-refresh-news');
    const retryBtn = document.getElementById('btn-news-retry');
    const emptyRetryBtn = document.getElementById('btn-news-empty-retry');
    const viewWeightsBtn = document.getElementById('btn-view-weights');
    const resetWeightsBtn = document.getElementById('btn-modal-reset-weights');
    const newsList = document.getElementById('news-list');

    if (refreshBtn) refreshBtn.addEventListener('click', () => loadNewsFeed(true));
    if (retryBtn) retryBtn.addEventListener('click', () => loadNewsFeed(true));
    if (emptyRetryBtn) emptyRetryBtn.addEventListener('click', () => loadNewsFeed(true));

    if (viewWeightsBtn) {
        viewWeightsBtn.addEventListener('click', () => {
            renderWeightsModal();
            openModal('modal-weights');
        });
    }

    if (resetWeightsBtn) {
        resetWeightsBtn.addEventListener('click', handleResetAdaptation);
    }

    if (newsList) {
        newsList.addEventListener('click', handleNewsListClick);
    }
}

export async function loadNewsFeed(forceRefresh = false) {
    if (newsAbortController) {
        newsAbortController.abort();
    }
    newsAbortController = new AbortController();

    const skeleton = document.getElementById('news-skeleton');
    const emptyState = document.getElementById('news-empty');
    const list = document.getElementById('news-list');
    const alertBanner = document.getElementById('news-alert-banner');
    const refreshBtn = document.getElementById('btn-refresh-news');

    const hasExistingItems = Boolean(store.getState().newsFeed?.items?.length);
    if (!hasExistingItems || forceRefresh) {
        if (skeleton) skeleton.hidden = false;
        if (list) list.hidden = true;
        if (emptyState) emptyState.hidden = true;
    }

    if (alertBanner) alertBanner.hidden = true;
    if (refreshBtn) refreshBtn.disabled = true;

    try {
        const feed = await api.news.getFeed(forceRefresh, newsAbortController.signal);
        store.set('newsFeed', feed);
        if (forceRefresh) {
            showToast('Лента новостей обновлена', 'success');
        }
        return feed;
    } catch (error) {
        if (error.name !== 'AbortError') {
            renderNetworkErrorState(error.message);
        }
        return null;
    } finally {
        if (refreshBtn) refreshBtn.disabled = false;
    }
}

function renderNetworkErrorState(message) {
    const skeleton = document.getElementById('news-skeleton');
    const emptyState = document.getElementById('news-empty');
    const list = document.getElementById('news-list');
    const alertBanner = document.getElementById('news-alert-banner');
    const alertText = document.getElementById('news-alert-text');
    const badge = document.getElementById('news-source-badge');

    if (skeleton) skeleton.hidden = true;

    if (badge) {
        badge.className = 'pill pill--error';
        badge.innerHTML = `<span class="status-dot"></span><span>Ошибка сети</span>`;
    }

    if (alertBanner && alertText) {
        alertBanner.classList.add('is-error');
        alertText.textContent = message || 'Не удалось загрузить ленту новостей.';
        alertBanner.hidden = false;
    }

    if (!store.getState().newsFeed?.items?.length) {
        if (list) list.hidden = true;
        if (emptyState) emptyState.hidden = false;
    } else if (list) {
        list.hidden = false;
    }

    refreshIcons();
}

function renderNewsFeed(feed) {
    if (!feed) return;

    const skeleton = document.getElementById('news-skeleton');
    const emptyState = document.getElementById('news-empty');
    const list = document.getElementById('news-list');
    const alertBanner = document.getElementById('news-alert-banner');
    const alertText = document.getElementById('news-alert-text');
    const badge = document.getElementById('news-source-badge');

    if (skeleton) skeleton.hidden = true;

    // Статус источника
    if (badge) {
        if (feed.isDegraded && feed.items.length === 0) {
            badge.className = 'pill pill--error';
            badge.innerHTML = `<span class="status-dot"></span><span>Нет связи</span>`;
        } else if (feed.isDegraded) {
            badge.className = 'pill pill--warn';
            badge.innerHTML = `<span class="status-dot"></span><span>Частичный сбой</span>`;
        } else if (feed.isFromCache) {
            badge.className = 'pill pill--indigo';
            badge.innerHTML = `<span class="status-dot"></span><span>Кеш RSS</span>`;
        } else {
            badge.className = 'pill pill--live';
            badge.innerHTML = `<span class="status-dot"></span><span>RSS Live</span>`;
        }
    }

    // Graceful Degradation баннер
    if (alertBanner && alertText) {
        if (feed.isDegraded && feed.statusMessage) {
            alertBanner.classList.toggle('is-error', feed.items.length === 0);
            alertText.textContent = feed.statusMessage;
            alertBanner.hidden = false;
        } else {
            alertBanner.hidden = true;
        }
    }

    if (!list || !emptyState) return;

    if (!feed.items || feed.items.length === 0) {
        list.hidden = true;
        list.innerHTML = '';
        emptyState.hidden = false;
        refreshIcons();
        return;
    }

    emptyState.hidden = true;
    list.hidden = false;

    const categoryIcons = getCategoryIconMap();

    list.innerHTML = feed.items.map((item) => {
        const icon = categoryIcons.get(item.category) || '📰';
        const safeUrl = sanitizeHttpUrl(item.url);
        const isExpanded = expandedExplainSet.has(item.articleHash);
        const isLiked = item.userFeedback === 'Like';
        const isDisliked = item.userFeedback === 'Dislike';
        const details = item.explainDetails;

        return `
            <article class="news-card"
                     data-hash="${escapeHtml(item.articleHash)}"
                     data-url="${escapeHtml(safeUrl)}"
                     data-title="${escapeHtml(item.title)}"
                     data-category="${escapeHtml(item.category)}">
                <div class="news-card-top">
                    <div class="news-meta-left">
                        <span class="pill pill--indigo">${escapeHtml(icon)} ${escapeHtml(item.categoryDisplayName)}</span>
                        <span class="news-source">${escapeHtml(item.sourceName)}</span>
                        <span>• ${escapeHtml(formatRelativeTime(item.publishedAtUtc))}</span>
                    </div>
                    <span class="news-score-pill tabular-nums" title="Итоговый скор релевантности">
                        ⚡ ${Number(item.relevanceScore).toFixed(2)}
                    </span>
                </div>

                <a href="${escapeHtml(safeUrl)}"
                   target="_blank"
                   rel="noopener noreferrer"
                   class="news-title-link">
                    ${escapeHtml(item.title)}
                </a>

                ${item.summary ? `<p class="news-summary">${escapeHtml(item.summary)}</p>` : ''}

                <div class="news-card-footer">
                    <button type="button"
                            class="explain-toggle-btn"
                            data-action="toggle-explain"
                            aria-expanded="${isExpanded ? 'true' : 'false'}">
                        <i data-lucide="brain-circuit" width="14" height="14"></i>
                        <span>Почему это показано мне?</span>
                    </button>

                    <div class="feedback-group">
                        <button type="button"
                                class="feedback-btn feedback-btn--like ${isLiked ? 'is-active' : ''}"
                                data-action="like"
                                aria-pressed="${isLiked ? 'true' : 'false'}">
                            <i data-lucide="thumbs-up" width="13" height="13"></i>
                            <span>Интересно</span>
                        </button>
                        <button type="button"
                                class="feedback-btn feedback-btn--dislike ${isDisliked ? 'is-active' : ''}"
                                data-action="dislike"
                                aria-pressed="${isDisliked ? 'true' : 'false'}">
                            <i data-lucide="thumbs-down" width="13" height="13"></i>
                            <span>Не интересно</span>
                        </button>
                    </div>
                </div>

                <div class="explain-drawer" ${isExpanded ? '' : 'hidden'}>
                    <div>${escapeHtml(item.explainReason)}</div>
                    <div class="explain-metrics tabular-nums">
                        <span>Вес категории: ${Number(details.categoryWeight).toFixed(2)}</span>
                        <span>• Свежесть: +${Number(details.freshnessBonus).toFixed(2)}</span>
                        <span>• Лайков в теме: ${details.likesCountInCategory}</span>
                        <span>• Дизлайков: ${details.dislikesCountInCategory}</span>
                    </div>
                </div>
            </article>
        `;
    }).join('');

    refreshIcons();
}

async function handleNewsListClick(event) {
    const actionBtn = event.target.closest('[data-action]');
    if (!actionBtn) return;

    const card = actionBtn.closest('.news-card');
    if (!card) return;

    const action = actionBtn.dataset.action;
    const hash = card.dataset.hash;

    if (action === 'toggle-explain') {
        const drawer = card.querySelector('.explain-drawer');
        if (!drawer) return;

        const willOpen = drawer.hidden;
        drawer.hidden = !willOpen;
        actionBtn.setAttribute('aria-expanded', willOpen ? 'true' : 'false');

        if (willOpen) {
            expandedExplainSet.add(hash);
        } else {
            expandedExplainSet.delete(hash);
        }
        return;
    }

    if (action === 'like' || action === 'dislike') {
        const feedbackType = action === 'like' ? 'Like' : 'Dislike';
        const articleUrl = card.dataset.url;
        const articleTitle = card.dataset.title;
        const category = card.dataset.category;

        const likeBtn = card.querySelector('[data-action="like"]');
        const dislikeBtn = card.querySelector('[data-action="dislike"]');
        if (likeBtn) {
            likeBtn.classList.toggle('is-active', feedbackType === 'Like');
            likeBtn.setAttribute('aria-pressed', feedbackType === 'Like' ? 'true' : 'false');
            likeBtn.disabled = true;
        }
        if (dislikeBtn) {
            dislikeBtn.classList.toggle('is-active', feedbackType === 'Dislike');
            dislikeBtn.setAttribute('aria-pressed', feedbackType === 'Dislike' ? 'true' : 'false');
            dislikeBtn.disabled = true;
        }

        try {
            const result = await api.news.sendFeedback({
                articleUrl,
                articleTitle,
                category,
                feedbackType
            });

            showToast(result.message, 'success');
            await loadNewsFeed(false);

            if (adaptationResetCallback) {
                await adaptationResetCallback();
            }
        } catch {
            await loadNewsFeed(false);
        }
    }
}

function renderWeightsModal() {
    const container = document.getElementById('weights-list');
    if (!container) return;

    const { profile, newsFeed } = store.getState();
    const categories = profile?.availableCategories || [];
    const weights = newsFeed?.categoryWeights || profile?.categoryWeights || {};

    if (categories.length === 0) {
        container.innerHTML = `<p class="card-subtitle">Данные категорий загружаются...</p>`;
        return;
    }

    const maxScale = Math.max(2.5, ...Object.values(weights).map(Number));

    container.innerHTML = categories.map((cat) => {
        const weight = Number(weights[cat.code] ?? cat.currentWeight ?? 1.0);
        const deltaPct = Math.round((weight - 1.0) * 100);
        const deltaText = deltaPct > 0 ? `+${deltaPct}%` : `${deltaPct}%`;
        const fillPercent = Math.min(100, Math.max(4, Math.round((weight / maxScale) * 100)));

        return `
            <div class="weight-row">
                <div class="weight-row-top">
                    <span>${escapeHtml(cat.icon)} ${escapeHtml(cat.displayName)}</span>
                    <span class="tabular-nums">${weight.toFixed(2)} (${deltaText})</span>
                </div>
                <div class="weight-bar-track">
                    <div class="weight-bar-fill" style="width: ${fillPercent}%;"></div>
                </div>
            </div>
        `;
    }).join('');
}

async function handleResetAdaptation() {
    const resetBtn = document.getElementById('btn-modal-reset-weights');
    if (resetBtn) resetBtn.disabled = true;

    try {
        const res = await api.news.resetAdaptation();
        showToast(res.message || 'Веса сброшены к базовым интересам', 'info');

        if (adaptationResetCallback) {
            await adaptationResetCallback();
        }
        await loadNewsFeed(false);
        renderWeightsModal();
    } finally {
        if (resetBtn) resetBtn.disabled = false;
    }
}

function getCategoryIconMap() {
    const map = new Map();
    const categories = store.getState().profile?.availableCategories || [];
    categories.forEach((cat) => map.set(cat.code, cat.icon));
    return map;
}