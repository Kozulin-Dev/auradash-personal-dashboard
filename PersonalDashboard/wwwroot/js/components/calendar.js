import { api } from '../api/client.js';
import { formatIsoDate, getLocalTodayIso, store } from '../state/store.js';

let summaryAbortController = null;

export function initCalendarModule() {
    const prevBtn = document.getElementById('btn-cal-prev');
    const nextBtn = document.getElementById('btn-cal-next');
    const todayBtn = document.getElementById('btn-cal-today');
    const grid = document.getElementById('calendar-grid');

    if (prevBtn) prevBtn.addEventListener('click', () => shiftMonth(-1));
    if (nextBtn) nextBtn.addEventListener('click', () => shiftMonth(1));
    if (todayBtn) {
        todayBtn.addEventListener('click', () => {
            const today = new Date();
            store.setCalendarMonth(today.getFullYear(), today.getMonth() + 1);
            store.setSelectedDate(formatIsoDate(today));
        });
    }

    if (grid) {
        grid.addEventListener('click', (event) => {
            const dayBtn = event.target.closest('.cal-day[data-date]');
            if (!dayBtn) return;
            store.setSelectedDate(dayBtn.dataset.date);
        });
    }

    store.subscribe('selectedDate', () => renderCalendar());
    store.subscribe('monthSummary', () => renderCalendar());
    store.subscribe('calendarMonth', ({ year, month }) => {
        renderCalendar();
        loadMonthSummary(year, month);
    });

    renderCalendar();
}

export async function loadMonthSummary(year = null, month = null) {
    const state = store.getState();
    const targetYear = year ?? state.calendarYear;
    const targetMonth = month ?? state.calendarMonth;

    if (summaryAbortController) {
        summaryAbortController.abort();
    }
    summaryAbortController = new AbortController();

    try {
        const summary = await api.habits.getCalendarSummary(
            targetYear,
            targetMonth,
            summaryAbortController.signal
        );
        store.set('monthSummary', summary);
    } catch (error) {
        if (error.name !== 'AbortError') {
            console.error('Не удалось загрузить сводку календаря:', error);
        }
    }
}

function shiftMonth(delta) {
    const { calendarYear, calendarMonth } = store.getState();
    const date = new Date(calendarYear, calendarMonth - 1 + delta, 1);
    store.setCalendarMonth(date.getFullYear(), date.getMonth() + 1);
}

function renderCalendar() {
    const monthLabel = document.getElementById('calendar-month-label');
    const grid = document.getElementById('calendar-grid');
    if (!grid) return;

    const { calendarYear, calendarMonth, selectedDate, monthSummary } = store.getState();
    const todayIso = getLocalTodayIso();

    const firstOfMonth = new Date(calendarYear, calendarMonth - 1, 1);
    if (monthLabel) {
        monthLabel.textContent = firstOfMonth.toLocaleDateString('ru-RU', {
            month: 'long',
            year: 'numeric'
        });
    }

    // Понедельник = 0 ... Воскресенье = 6
    const startWeekday = (firstOfMonth.getDay() + 6) % 7;
    const daysInMonth = new Date(calendarYear, calendarMonth, 0).getDate();

    const activityMap = new Map();
    if (monthSummary && monthSummary.year === calendarYear && monthSummary.month === calendarMonth) {
        (monthSummary.days || []).forEach((d) => activityMap.set(d.date, d));
    }

    const totalCells = Math.ceil((startWeekday + daysInMonth) / 7) * 7;
    const fragment = document.createDocumentFragment();

    for (let cellIndex = 0; cellIndex < totalCells; cellIndex++) {
        const dayOffset = cellIndex - startWeekday;
        const cellDate = new Date(calendarYear, calendarMonth - 1, 1 + dayOffset);
        const iso = formatIsoDate(cellDate);
        const isOutside = cellDate.getMonth() !== calendarMonth - 1;
        const isToday = iso === todayIso;
        const isSelected = iso === selectedDate;
        const activity = activityMap.get(iso);

        const btn = document.createElement('button');
        btn.type = 'button';
        btn.className = 'cal-day';
        btn.dataset.date = iso;
        btn.setAttribute('role', 'gridcell');
        btn.setAttribute('aria-selected', isSelected ? 'true' : 'false');

        if (isOutside) btn.classList.add('cal-day--outside');
        if (isToday) btn.classList.add('cal-day--today');
        if (isSelected) btn.classList.add('cal-day--selected');

        const dayNum = document.createElement('span');
        dayNum.textContent = String(cellDate.getDate());
        btn.appendChild(dayNum);

        if (activity && activity.completedCount > 0) {
            const dot = document.createElement('span');
            dot.className = 'cal-day-dot';
            btn.title = `Выполнено: ${activity.completedCount} из ${activity.totalActiveHabits}`;
            btn.appendChild(dot);
        }

        fragment.appendChild(btn);
    }

    grid.replaceChildren(fragment);
}