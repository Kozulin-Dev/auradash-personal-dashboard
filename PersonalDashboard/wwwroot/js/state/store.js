export function formatIsoDate(date) {
    const year = date.getFullYear();
    const month = String(date.getMonth() + 1).padStart(2, '0');
    const day = String(date.getDate()).padStart(2, '0');
    return `${year}-${month}-${day}`;
}

export function parseIsoDate(isoString) {
    const [year, month, day] = isoString.split('-').map(Number);
    return new Date(year, month - 1, day);
}

export function getLocalTodayIso() {
    return formatIsoDate(new Date());
}

export function formatDisplayDate(isoString) {
    const todayIso = getLocalTodayIso();
    const yesterdayDate = new Date();
    yesterdayDate.setDate(yesterdayDate.getDate() - 1);
    const yesterdayIso = formatIsoDate(yesterdayDate);

    const parsed = parseIsoDate(isoString);
    const formatted = parsed.toLocaleDateString('ru-RU', {
        day: 'numeric',
        month: 'long'
    });

    if (isoString === todayIso) return `Сегодня, ${formatted}`;
    if (isoString === yesterdayIso) return `Вчера, ${formatted}`;

    return parsed.toLocaleDateString('ru-RU', {
        day: 'numeric',
        month: 'long',
        year: 'numeric'
    });
}

export function formatRelativeTime(utcIsoString) {
    if (!utcIsoString) return '';
    const date = new Date(utcIsoString);
    if (Number.isNaN(date.getTime())) return '';

    const diffMs = Date.now() - date.getTime();
    const diffMin = Math.floor(diffMs / 60000);

    if (diffMin < 1) return 'только что';
    if (diffMin < 60) return `${diffMin} мин назад`;

    const diffHours = Math.floor(diffMin / 60);
    if (diffHours < 24) return `${diffHours} ч назад`;

    const diffDays = Math.floor(diffHours / 24);
    if (diffDays === 1) return 'вчера';
    if (diffDays < 7) return `${diffDays} дн. назад`;

    return date.toLocaleDateString('ru-RU');
}

class DashboardStore extends EventTarget {
    constructor() {
        super();
        const now = new Date();
        this._state = {
            selectedDate: formatIsoDate(now),
            calendarYear: now.getFullYear(),
            calendarMonth: now.getMonth() + 1,
            profile: null,
            habitsBoard: null,
            monthSummary: null,
            entertainment: null,
            newsFeed: null
        };
    }

    getState() {
        return this._state;
    }

    set(key, value) {
        this._state = { ...this._state, [key]: value };
        this.dispatchEvent(new CustomEvent(`change:${key}`, { detail: value }));
        this.dispatchEvent(new CustomEvent('change', { detail: { key, value } }));
    }

    subscribe(key, handler) {
        const listener = (event) => handler(event.detail, this._state);
        this.addEventListener(`change:${key}`, listener);
        return () => this.removeEventListener(`change:${key}`, listener);
    }

    setSelectedDate(isoDate) {
        if (!isoDate || this._state.selectedDate === isoDate) return;
        const parsed = parseIsoDate(isoDate);
        const year = parsed.getFullYear();
        const month = parsed.getMonth() + 1;

        const monthChanged = year !== this._state.calendarYear || month !== this._state.calendarMonth;

        this._state = {
            ...this._state,
            selectedDate: isoDate,
            calendarYear: year,
            calendarMonth: month
        };

        this.dispatchEvent(new CustomEvent('change:selectedDate', { detail: isoDate }));
        if (monthChanged) {
            this.dispatchEvent(new CustomEvent('change:calendarMonth', { detail: { year, month } }));
        }
    }

    setCalendarMonth(year, month) {
        if (year === this._state.calendarYear && month === this._state.calendarMonth) return;
        this._state = {
            ...this._state,
            calendarYear: year,
            calendarMonth: month
        };
        this.dispatchEvent(new CustomEvent('change:calendarMonth', { detail: { year, month } }));
    }
}

export const store = new DashboardStore();