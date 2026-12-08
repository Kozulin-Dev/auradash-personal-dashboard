import { showToast } from '../components/toasts.js';

export class ApiError extends Error {
    constructor(status, title, detail, validationErrors = null) {
        super(detail || title || `HTTP ошибка ${status}`);
        this.name = 'ApiError';
        this.status = status;
        this.title = title;
        this.detail = detail;
        this.validationErrors = validationErrors;
    }
}

async function request(url, { method = 'GET', body = null, signal = null, silentErrors = false } = {}) {
    const headers = {
        Accept: 'application/json'
    };

    const fetchOptions = {
        method,
        headers,
        signal
    };

    if (body !== null) {
        headers['Content-Type'] = 'application/json';
        fetchOptions.body = JSON.stringify(body);
    }

    try {
        const response = await fetch(url, fetchOptions);

        if (response.status === 204) {
            return null;
        }

        const contentType = response.headers.get('content-type') || '';
        const isJson = contentType.includes('application/json') || contentType.includes('application/problem+json');
        const payload = isJson ? await response.json() : await response.text();

        if (!response.ok) {
            const apiError = parseProblemDetails(response.status, payload);
            if (!silentErrors) {
                showToast(apiError.message, 'error');
            }
            throw apiError;
        }

        return payload;
    } catch (error) {
        if (error.name === 'AbortError') {
            throw error;
        }

        if (error instanceof ApiError) {
            throw error;
        }

        const networkError = new ApiError(0, 'Ошибка сети', 'Не удалось связаться с сервером.');
        if (!silentErrors) {
            showToast(networkError.message, 'error');
        }
        throw networkError;
    }
}

function parseProblemDetails(status, payload) {
    if (payload && typeof payload === 'object') {
        let validationMessage = null;
        if (payload.errors && typeof payload.errors === 'object') {
            const messages = Object.values(payload.errors).flat().filter(Boolean);
            if (messages.length > 0) {
                validationMessage = messages.join(' ');
            }
        }

        const title = payload.title || `Ошибка ${status}`;
        const detail = validationMessage || payload.detail || payload.message || title;
        return new ApiError(status, title, detail, payload.errors || null);
    }

    return new ApiError(status, `Ошибка ${status}`, typeof payload === 'string' && payload ? payload : `HTTP ${status}`);
}

export const api = {
    system: {
        health: (signal) => request('/api/system/health', { signal, silentErrors: true })
    },
    profile: {
        get: (signal) => request('/api/profile', { signal }),
        update: (dto, signal) => request('/api/profile', { method: 'PUT', body: dto, signal, silentErrors: true }),
        getCategories: (signal) => request('/api/profile/categories', { signal })
    },
    habits: {
        getForDate: (dateIso, signal) => request(`/api/habits?date=${encodeURIComponent(dateIso)}`, { signal }),
        create: (dto, signal) => request('/api/habits', { method: 'POST', body: dto, signal, silentErrors: true }),
        remove: (id, signal) => request(`/api/habits/${id}`, { method: 'DELETE', signal }),
        toggle: (id, dateIso, signal) => request(`/api/habits/${id}/toggle?date=${encodeURIComponent(dateIso)}`, { method: 'POST', signal }),
        getCalendarSummary: (year, month, signal) => request(`/api/habits/calendar-summary?year=${year}&month=${month}`, { signal })
    },
    entertainment: {
        getForDate: (dateIso, signal) => request(`/api/entertainment?date=${encodeURIComponent(dateIso)}`, { signal }),
        drawTarot: (dateIso, signal) => request(`/api/entertainment/tarot/draw?date=${encodeURIComponent(dateIso)}`, { method: 'POST', signal }),
        resetTarot: (dateIso, signal) => request(`/api/entertainment/tarot/reset?date=${encodeURIComponent(dateIso)}`, { method: 'POST', signal }),
        rollDice: (dateIso, signal) => request(`/api/entertainment/dice/roll?date=${encodeURIComponent(dateIso)}`, { method: 'POST', signal })
    },
    news: {
        getFeed: (forceRefresh = false, signal = null) =>
            request(`/api/news?forceRefresh=${forceRefresh ? 'true' : 'false'}`, { signal, silentErrors: true }),
        sendFeedback: (dto, signal) => request('/api/news/feedback', { method: 'POST', body: dto, signal }),
        resetAdaptation: (signal) => request('/api/news/reset-adaptation', { method: 'POST', signal })
    }
};