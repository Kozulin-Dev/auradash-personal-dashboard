import { api } from '../api/client.js';
import { store } from '../state/store.js';
import { showToast } from './toasts.js';

let entertainmentAbortController = null;

const DICE_INTERPRETATIONS = {
    1: 'Выпала 1 — время сделать паузу и проверить базовые вещи.',
    2: 'Выпала 2 — стоит рассмотреть альтернативу или посоветоваться.',
    3: 'Выпала 3 — нейтральный баланс: действуйте осторожно, но уверенно.',
    4: 'Выпала 4 — устойчивый результат, фундамент надежен.',
    5: 'Выпала 5 — отличный импульс! Инициатива принесет плоды.',
    6: 'Выпала 6 — максимальная удача для смелого шага!'
};

export function initEntertainmentModule() {
    store.subscribe('entertainment', renderEntertainment);

    const drawBtn = document.getElementById('btn-draw-tarot');
    const resetBtn = document.getElementById('btn-reset-tarot');
    const rollBtn = document.getElementById('btn-roll-dice');

    if (drawBtn) drawBtn.addEventListener('click', handleDrawTarot);
    if (resetBtn) resetBtn.addEventListener('click', handleResetTarot);
    if (rollBtn) rollBtn.addEventListener('click', handleRollDice);
}

export async function loadEntertainmentForDate(dateIso = store.getState().selectedDate) {
    if (entertainmentAbortController) {
        entertainmentAbortController.abort();
    }
    entertainmentAbortController = new AbortController();

    try {
        const data = await api.entertainment.getForDate(dateIso, entertainmentAbortController.signal);
        store.set('entertainment', data);
        return data;
    } catch (error) {
        if (error.name !== 'AbortError') {
            console.error('Ошибка загрузки блока развлечений:', error);
        }
        return null;
    }
}

function renderEntertainment(data) {
    if (!data) return;

    const focusEl = document.getElementById('affirmation-focus');
    const affirmationEl = document.getElementById('affirmation-text');
    const zodiacTagEl = document.getElementById('horoscope-zodiac-tag');
    const horoscopeEl = document.getElementById('horoscope-text');

    if (focusEl) focusEl.textContent = data.affirmationFocusArea || 'Настрой дня';
    if (affirmationEl) affirmationEl.textContent = `«${data.affirmationText}»`;
    if (zodiacTagEl) zodiacTagEl.textContent = data.zodiacSign || 'Астро';
    if (horoscopeEl) horoscopeEl.textContent = data.horoscopeText;

    const tarotCardEl = document.getElementById('tarot-card');
    if (data.tarotCard && data.isTarotLocked) {
        populateTarotFront(data.tarotCard);
        if (tarotCardEl) tarotCardEl.classList.add('is-flipped');
    } else {
        if (tarotCardEl) tarotCardEl.classList.remove('is-flipped');
    }

    const diceCube = document.getElementById('dice-cube');
    const diceValEl = document.getElementById('dice-result-value');
    const diceInterpEl = document.getElementById('dice-interpretation');

    if (data.diceRollValue) {
        if (diceCube) diceCube.dataset.value = String(data.diceRollValue);
        if (diceValEl) diceValEl.textContent = `Грань: ${data.diceRollValue}`;
        if (diceInterpEl) {
            diceInterpEl.textContent = DICE_INTERPRETATIONS[data.diceRollValue] || `Выпало число ${data.diceRollValue}`;
        }
    } else {
        if (diceCube) diceCube.dataset.value = '5';
        if (diceValEl) diceValEl.textContent = 'Грань: —';
        if (diceInterpEl) diceInterpEl.textContent = 'Бросьте кубик для случайного решения дня.';
    }
}

function populateTarotFront(card) {
    const arcanaEl = document.getElementById('tarot-arcana');
    const symbolEl = document.getElementById('tarot-symbol');
    const nameEl = document.getElementById('tarot-name');
    const keywordsEl = document.getElementById('tarot-keywords');
    const meaningEl = document.getElementById('tarot-meaning');
    const adviceEl = document.getElementById('tarot-advice');

    if (arcanaEl) {
        arcanaEl.textContent = card.arcanaNumber !== null && card.arcanaNumber !== undefined
            ? `Аркан ${toRoman(card.arcanaNumber)}`
            : 'Старший Аркан';
    }
    if (symbolEl) symbolEl.textContent = card.symbol || '🃏';
    if (nameEl) nameEl.textContent = card.name || '';
    if (keywordsEl) keywordsEl.textContent = card.keywords || '';
    if (meaningEl) meaningEl.textContent = card.meaning || '';
    if (adviceEl) adviceEl.textContent = card.advice ? `Совет: ${card.advice}` : '';
}

async function handleDrawTarot() {
    const drawBtn = document.getElementById('btn-draw-tarot');
    const tarotCardEl = document.getElementById('tarot-card');
    const { selectedDate } = store.getState();

    if (drawBtn) drawBtn.disabled = true;
    try {
        const res = await api.entertainment.drawTarot(selectedDate);
        if (res.tarotCard) {
            populateTarotFront(res.tarotCard);
        }
        if (tarotCardEl) {
            tarotCardEl.classList.add('is-flipped');
        }
        showToast(res.message, res.success ? 'success' : 'info');
    } finally {
        if (drawBtn) drawBtn.disabled = false;
    }
}

async function handleResetTarot() {
    const resetBtn = document.getElementById('btn-reset-tarot');
    const tarotCardEl = document.getElementById('tarot-card');
    const { selectedDate } = store.getState();

    if (resetBtn) resetBtn.disabled = true;
    try {
        const updated = await api.entertainment.resetTarot(selectedDate);
        if (tarotCardEl) {
            tarotCardEl.classList.remove('is-flipped');
        }
        store.set('entertainment', updated);
        showToast('Карта дня сброшена — можно вытянуть новую', 'info');
    } finally {
        if (resetBtn) resetBtn.disabled = false;
    }
}

async function handleRollDice() {
    const rollBtn = document.getElementById('btn-roll-dice');
    const diceCube = document.getElementById('dice-cube');
    const diceValEl = document.getElementById('dice-result-value');
    const diceInterpEl = document.getElementById('dice-interpretation');
    const { selectedDate } = store.getState();

    if (rollBtn) rollBtn.disabled = true;
    if (diceCube) diceCube.classList.add('is-rolling');
    if (diceInterpEl) diceInterpEl.textContent = 'Кубик в воздухе...';

    try {
        const [result] = await Promise.all([
            api.entertainment.rollDice(selectedDate),
            new Promise((resolve) => window.setTimeout(resolve, 650))
        ]);

        if (diceCube) {
            diceCube.classList.remove('is-rolling');
            void diceCube.offsetWidth;
            diceCube.dataset.value = String(result.value);
        }

        if (diceValEl) diceValEl.textContent = `Грань: ${result.value}`;
        if (diceInterpEl) diceInterpEl.textContent = result.interpretation;

        showToast(`На кубике выпало: ${result.value}`, 'success');
    } catch {
        if (diceCube) diceCube.classList.remove('is-rolling');
    } finally {
        if (rollBtn) rollBtn.disabled = false;
    }
}

function toRoman(num) {
    if (num === 0) return '0';
    const numerals = [
        [20, 'XX'], [10, 'X'], [9, 'IX'], [5, 'V'], [4, 'IV'], [1, 'I']
    ];
    let n = num;
    let out = '';
    for (const [val, sym] of numerals) {
        while (n >= val) {
            out += sym;
            n -= val;
        }
    }
    return out;
}