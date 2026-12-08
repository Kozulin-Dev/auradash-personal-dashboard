import { api } from './api/client.js';
import { initCalendarModule, loadMonthSummary } from './components/calendar.js';
import { initEntertainmentModule, loadEntertainmentForDate } from './components/entertainment.js';
import { initHabitsModule, loadHabitsForDate } from './components/habits.js';
import { initNewsModule, loadNewsFeed } from './components/news.js';
import { initProfileModule, loadProfile } from './components/profile.js';
import { initTheme } from './components/theme.js';
import { initModalCloseDelegation, refreshIcons } from './components/toasts.js';
import { store } from './state/store.js';

async function bootstrap() {
    initTheme();
    initModalCloseDelegation();
    renderHeaderDate();

    initProfileModule({
        onProfileUpdated: async () => {
            const { selectedDate } = store.getState();
            await Promise.all([
                loadEntertainmentForDate(selectedDate),
                loadNewsFeed(false)
            ]);
        }
    });

    initCalendarModule();

    initHabitsModule({
        onHabitsChanged: async () => {
            await loadMonthSummary();
        }
    });

    initEntertainmentModule();

    initNewsModule({
        onAdaptationReset: async () => {
            await loadProfile();
        }
    });

    // Реактивная синхронизация при переключении даты в календаре
    store.subscribe('selectedDate', (newDate) => {
        Promise.all([
            loadHabitsForDate(newDate, true),
            loadEntertainmentForDate(newDate)
        ]);
    });

    const { selectedDate, calendarYear, calendarMonth } = store.getState();

    await Promise.all([
        verifyBackendStatus(),
        loadProfile(),
        loadHabitsForDate(selectedDate, true),
        loadMonthSummary(calendarYear, calendarMonth),
        loadEntertainmentForDate(selectedDate),
        loadNewsFeed(false)
    ]);

    refreshIcons();
}

function renderHeaderDate() {
    const subtitle = document.getElementById('header-date-subtitle');
    if (!subtitle) return;

    const formatted = new Date().toLocaleDateString('ru-RU', {
        weekday: 'long',
        day: 'numeric',
        month: 'long'
    });

    subtitle.textContent = `Сегодня: ${formatted}`;
}

async function verifyBackendStatus() {
    const pill = document.getElementById('api-status-pill');
    if (!pill) return;

    try {
        await api.system.health();
        pill.className = 'pill pill--live';
        pill.innerHTML = `<span class="status-dot"></span><span class="btn-label-hide-xs">SQLite Sync</span>`;
    } catch {
        pill.className = 'pill pill--error';
        pill.innerHTML = `<span class="status-dot"></span><span class="btn-label-hide-xs">Offline</span>`;
    }
}

if (document.readyState === 'loading') {
    document.addEventListener('DOMContentLoaded', bootstrap);
} else {
    bootstrap();
}