import { api } from '../api/client.js';
import { getLocalTodayIso, parseIsoDate, store } from '../state/store.js';
import { closeModal, escapeHtml, openModal, showToast } from './toasts.js';

let profileChangedCallback = null;
let selectedInterestsDraft = new Set();

export function initProfileModule({ onProfileUpdated } = {}) {
    profileChangedCallback = onProfileUpdated || null;

    store.subscribe('profile', renderProfile);

    const openButtons = [
        document.getElementById('btn-edit-profile'),
        document.getElementById('btn-header-profile')
    ];

    openButtons.forEach((btn) => {
        if (btn) btn.addEventListener('click', openProfileModal);
    });

    const form = document.getElementById('form-profile');
    if (form) {
        form.addEventListener('submit', handleProfileSubmit);
    }

    const interestsGrid = document.getElementById('modal-interests-grid');
    if (interestsGrid) {
        interestsGrid.addEventListener('click', (event) => {
            const chip = event.target.closest('.chip-option');
            if (!chip) return;
            const code = chip.dataset.code;
            if (!code) return;

            if (selectedInterestsDraft.has(code)) {
                selectedInterestsDraft.delete(code);
                chip.classList.remove('is-selected');
            } else {
                selectedInterestsDraft.add(code);
                chip.classList.add('is-selected');
            }
        });
    }
}

export async function loadProfile() {
    const profile = await api.profile.get();
    store.set('profile', profile);
    return profile;
}

function renderProfile(profile) {
    if (!profile) return;

    const avatarEl = document.getElementById('profile-avatar');
    const nameEl = document.getElementById('profile-name');
    const birthEl = document.getElementById('profile-birthdate');
    const ageYearsEl = document.getElementById('age-years');
    const ageMonthsEl = document.getElementById('age-months');
    const ageDaysEl = document.getElementById('age-days');
    const zodiacSymbolEl = document.getElementById('zodiac-symbol');
    const zodiacNameEl = document.getElementById('zodiac-name');
    const zodiacElementEl = document.getElementById('zodiac-element');
    const interestsEl = document.getElementById('profile-interests');

    const cleanName = (profile.displayName || 'П').trim();
    if (avatarEl) avatarEl.textContent = cleanName.charAt(0).toUpperCase() || 'П';
    if (nameEl) nameEl.textContent = cleanName;

    if (birthEl) {
        if (profile.birthDate) {
            const formatted = parseIsoDate(profile.birthDate).toLocaleDateString('ru-RU', {
                day: 'numeric',
                month: 'long',
                year: 'numeric'
            });
            birthEl.textContent = `Дата рождения: ${formatted}`;
        } else {
            birthEl.textContent = 'Дата рождения не указана';
        }
    }

    if (profile.age) {
        if (ageYearsEl) ageYearsEl.textContent = String(profile.age.years);
        if (ageMonthsEl) ageMonthsEl.textContent = String(profile.age.months);
        if (ageDaysEl) ageDaysEl.textContent = String(profile.age.days);
    } else {
        if (ageYearsEl) ageYearsEl.textContent = '—';
        if (ageMonthsEl) ageMonthsEl.textContent = '—';
        if (ageDaysEl) ageDaysEl.textContent = '—';
    }

    if (profile.zodiacSign) {
        if (zodiacSymbolEl) zodiacSymbolEl.textContent = profile.zodiacSymbol || '✨';
        if (zodiacNameEl) zodiacNameEl.textContent = profile.zodiacSign;
        if (zodiacElementEl) zodiacElementEl.textContent = `Стихия: ${profile.zodiacElement || 'Космос'}`;
    } else {
        if (zodiacSymbolEl) zodiacSymbolEl.textContent = '✨';
        if (zodiacNameEl) zodiacNameEl.textContent = 'Знак не определен';
        if (zodiacElementEl) zodiacElementEl.textContent = 'Укажите дату рождения';
    }

    if (interestsEl) {
        const selected = (profile.availableCategories || []).filter((c) => c.isSelected);
        if (selected.length === 0) {
            interestsEl.innerHTML = `<span class="card-subtitle">Интересы не выбраны — нажмите «Настроить», чтобы персонализировать новости.</span>`;
        } else {
            interestsEl.innerHTML = selected
                .map((cat) => `<span class="interest-tag">${escapeHtml(cat.icon)} ${escapeHtml(cat.displayName)}</span>`)
                .join('');
        }
    }
}

function openProfileModal() {
    const profile = store.getState().profile;
    const nameInput = document.getElementById('input-display-name');
    const birthInput = document.getElementById('input-birth-date');
    const errorBox = document.getElementById('profile-form-error');
    const grid = document.getElementById('modal-interests-grid');

    if (errorBox) errorBox.hidden = true;

    const todayIso = getLocalTodayIso();
    if (birthInput) {
        birthInput.max = todayIso;
        birthInput.min = '1900-01-01';
    }

    if (profile) {
        if (nameInput) nameInput.value = profile.displayName || '';
        if (birthInput) birthInput.value = profile.birthDate || '';
        selectedInterestsDraft = new Set(profile.interests || []);

        if (grid) {
            grid.innerHTML = (profile.availableCategories || [])
                .map((cat) => {
                    const isSelected = selectedInterestsDraft.has(cat.code);
                    return `
                        <button type="button"
                                class="chip-option ${isSelected ? 'is-selected' : ''}"
                                data-code="${escapeHtml(cat.code)}">
                            ${escapeHtml(cat.icon)} ${escapeHtml(cat.displayName)}
                        </button>`;
                })
                .join('');
        }
    }

    openModal('modal-profile');
}

async function handleProfileSubmit(event) {
    event.preventDefault();

    const nameInput = document.getElementById('input-display-name');
    const birthInput = document.getElementById('input-birth-date');
    const errorBox = document.getElementById('profile-form-error');
    const saveBtn = document.getElementById('btn-save-profile');

    const displayName = (nameInput?.value || '').trim();
    const birthDate = birthInput?.value ? birthInput.value : null;

    if (!displayName) {
        showProfileError(errorBox, 'Введите ваше имя.');
        return;
    }

    if (birthDate) {
        const todayIso = getLocalTodayIso();
        if (birthDate > todayIso) {
            showProfileError(errorBox, 'Дата рождения не может быть в будущем.');
            return;
        }
        if (birthDate < '1900-01-01') {
            showProfileError(errorBox, 'Дата рождения не может быть раньше 01.01.1900.');
            return;
        }
    }

    if (errorBox) errorBox.hidden = true;
    if (saveBtn) saveBtn.disabled = true;

    try {
        const updated = await api.profile.update({
            displayName,
            birthDate,
            interests: Array.from(selectedInterestsDraft)
        });

        store.set('profile', updated);
        closeModal('modal-profile');
        showToast('Профиль и интересы обновлены', 'success');

        if (profileChangedCallback) {
            await profileChangedCallback(updated);
        }
    } catch (err) {
        showProfileError(errorBox, err.message);
    } finally {
        if (saveBtn) saveBtn.disabled = false;
    }
}

function showProfileError(errorBox, message) {
    if (!errorBox) return;
    errorBox.textContent = message;
    errorBox.hidden = false;
}