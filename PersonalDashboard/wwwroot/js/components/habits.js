import { api } from '../api/client.js';
import { formatDisplayDate, store } from '../state/store.js';
import {
    closeModal,
    escapeHtml,
    openModal,
    refreshIcons,
    sanitizeHexColor,
    showToast
} from './toasts.js';

let habitsAbortController = null;
let habitsChangedCallback = null;
let selectedIcon = '✨';
let selectedColor = '#6366F1';

export function initHabitsModule({ onHabitsChanged } = {}) {
    habitsChangedCallback = onHabitsChanged || null;

    store.subscribe('habitsBoard', renderHabitsBoard);

    const openButtons = [
        document.getElementById('btn-add-habit'),
        document.getElementById('btn-empty-add-habit')
    ];

    openButtons.forEach((btn) => {
        if (btn) btn.addEventListener('click', openCreateHabitModal);
    });

    const habitsList = document.getElementById('habits-list');
    if (habitsList) {
        habitsList.addEventListener('click', handleHabitListClick);
    }

    const iconPicker = document.getElementById('habit-icon-picker');
    if (iconPicker) {
        iconPicker.addEventListener('click', (event) => {
            const chip = event.target.closest('[data-icon]');
            if (!chip) return;
            selectedIcon = chip.dataset.icon || '✨';
            iconPicker.querySelectorAll('.chip-option').forEach((el) => {
                el.classList.toggle('is-selected', el === chip);
            });
        });
    }

    const colorPicker = document.getElementById('habit-color-picker');
    if (colorPicker) {
        colorPicker.addEventListener('click', (event) => {
            const swatch = event.target.closest('[data-color]');
            if (!swatch) return;
            selectedColor = swatch.dataset.color || '#6366F1';
            colorPicker.querySelectorAll('.color-swatch').forEach((el) => {
                el.classList.toggle('is-selected', el === swatch);
            });
        });
    }

    const form = document.getElementById('form-habit');
    if (form) {
        form.addEventListener('submit', handleCreateHabitSubmit);
    }
}

export async function loadHabitsForDate(dateIso = store.getState().selectedDate, showSkeleton = true) {
    if (habitsAbortController) {
        habitsAbortController.abort();
    }
    habitsAbortController = new AbortController();

    const skeleton = document.getElementById('habits-skeleton');
    const emptyState = document.getElementById('habits-empty');
    const list = document.getElementById('habits-list');

    if (showSkeleton && skeleton && list && emptyState) {
        skeleton.hidden = false;
        list.hidden = true;
        emptyState.hidden = true;
    }

    try {
        const board = await api.habits.getForDate(dateIso, habitsAbortController.signal);
        store.set('habitsBoard', board);
        return board;
    } catch (error) {
        if (error.name !== 'AbortError') {
            if (skeleton) skeleton.hidden = true;
            if (list) list.hidden = false;
        }
        return null;
    }
}

function renderHabitsBoard(board) {
    if (!board) return;

    const dateLabel = document.getElementById('habits-selected-date-label');
    const progressText = document.getElementById('habits-progress-text');
    const progressBar = document.getElementById('habits-progressbar');
    const progressFill = document.getElementById('habits-progress-fill');
    const skeleton = document.getElementById('habits-skeleton');
    const emptyState = document.getElementById('habits-empty');
    const list = document.getElementById('habits-list');

    if (skeleton) skeleton.hidden = true;
    if (dateLabel) dateLabel.textContent = formatDisplayDate(board.date);
    if (progressText) {
        progressText.textContent = `${board.completedCount} / ${board.totalCount} (${board.completionPercent}%)`;
    }
    if (progressBar) {
        progressBar.setAttribute('aria-valuenow', String(board.completionPercent));
    }
    if (progressFill) {
        progressFill.style.width = `${board.completionPercent}%`;
    }

    if (!list || !emptyState) return;

    if (!board.habits || board.habits.length === 0) {
        list.hidden = true;
        list.innerHTML = '';
        emptyState.hidden = false;
        refreshIcons();
        return;
    }

    emptyState.hidden = true;
    list.hidden = false;

    list.innerHTML = board.habits.map((habit) => {
        const safeColor = sanitizeHexColor(habit.color);
        const completedClass = habit.isCompleted ? 'is-completed' : '';
        const descHtml = habit.description
            ? `<div class="habit-desc">${escapeHtml(habit.description)}</div>`
            : '';

        return `
            <article class="habit-item ${completedClass}" data-habit-id="${habit.habitId}" style="border-left: 3px solid ${safeColor};">
                <div class="habit-main">
                    <button type="button"
                            class="habit-checkbox"
                            data-action="toggle"
                            aria-label="Отметить привычку ${escapeHtml(habit.title)}"
                            aria-pressed="${habit.isCompleted ? 'true' : 'false'}">
                        <i data-lucide="check" width="14" height="14"></i>
                    </button>
                    <div class="habit-icon-pill">${escapeHtml(habit.icon)}</div>
                    <div class="habit-text">
                        <div class="habit-title">${escapeHtml(habit.title)}</div>
                        ${descHtml}
                    </div>
                </div>
                <div class="habit-meta-actions">
                    <span class="streak-badge tabular-nums" title="Лучшая серия: ${habit.bestStreak} дн.">
                        🔥 ${habit.currentStreak} дн.
                    </span>
                    <button type="button"
                            class="btn btn-danger-ghost"
                            data-action="delete"
                            aria-label="Удалить привычку ${escapeHtml(habit.title)}">
                        <i data-lucide="trash-2" width="15" height="15"></i>
                    </button>
                </div>
            </article>
        `;
    }).join('');

    refreshIcons();
}

async function handleHabitListClick(event) {
    const actionBtn = event.target.closest('[data-action]');
    if (!actionBtn) return;

    const itemEl = actionBtn.closest('[data-habit-id]');
    if (!itemEl) return;

    const habitId = Number(itemEl.dataset.habitId);
    const action = actionBtn.dataset.action;
    const { selectedDate } = store.getState();

    if (action === 'toggle') {
        actionBtn.disabled = true;
        try {
            const result = await api.habits.toggle(habitId, selectedDate);
            if (result) {
                await loadHabitsForDate(selectedDate, false);
                if (habitsChangedCallback) {
                    await habitsChangedCallback();
                }
                if (result.isCompleted) {
                    showToast(`Выполнено! Серия: ${result.currentStreak} дн.`, 'success');
                }
            }
        } catch {
            // Ошибка уже показана через ApiClient
        } finally {
            actionBtn.disabled = false;
        }
    }

    if (action === 'delete') {
        const title = itemEl.querySelector('.habit-title')?.textContent || 'привычку';
        if (!window.confirm(`Удалить привычку «${title}»?`)) return;

        actionBtn.disabled = true;
        try {
            await api.habits.remove(habitId);
            showToast('Привычка удалена', 'info');
            await loadHabitsForDate(selectedDate, false);
            if (habitsChangedCallback) {
                await habitsChangedCallback();
            }
        } finally {
            actionBtn.disabled = false;
        }
    }
}

function openCreateHabitModal() {
    const form = document.getElementById('form-habit');
    const errorBox = document.getElementById('habit-form-error');
    if (form) form.reset();
    if (errorBox) errorBox.hidden = true;

    selectedIcon = '✨';
    selectedColor = '#6366F1';

    document.querySelectorAll('#habit-icon-picker .chip-option').forEach((el) => {
        el.classList.toggle('is-selected', el.dataset.icon === selectedIcon);
    });
    document.querySelectorAll('#habit-color-picker .color-swatch').forEach((el) => {
        el.classList.toggle('is-selected', el.dataset.color === selectedColor);
    });

    openModal('modal-habit');
}

async function handleCreateHabitSubmit(event) {
    event.preventDefault();

    const titleInput = document.getElementById('input-habit-title');
    const descInput = document.getElementById('input-habit-desc');
    const errorBox = document.getElementById('habit-form-error');
    const saveBtn = document.getElementById('btn-save-habit');

    const title = (titleInput?.value || '').trim();
    const description = (descInput?.value || '').trim();

    if (!title) {
        if (errorBox) {
            errorBox.textContent = 'Введите название привычки.';
            errorBox.hidden = false;
        }
        return;
    }

    if (errorBox) errorBox.hidden = true;
    if (saveBtn) saveBtn.disabled = true;

    try {
        await api.habits.create({
            title,
            description: description || null,
            icon: selectedIcon,
            color: selectedColor
        });

        closeModal('modal-habit');
        showToast('Новая привычка добавлена', 'success');

        await loadHabitsForDate(store.getState().selectedDate, false);
        if (habitsChangedCallback) {
            await habitsChangedCallback();
        }
    } catch (err) {
        if (errorBox) {
            errorBox.textContent = err.message;
            errorBox.hidden = false;
        }
    } finally {
        if (saveBtn) saveBtn.disabled = false;
    }
}