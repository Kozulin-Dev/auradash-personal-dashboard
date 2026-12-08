const toastContainer = document.getElementById('toast-container');

const TOAST_ICONS = {
    success: 'check-circle-2',
    error: 'alert-circle',
    info: 'info'
};

export function showToast(message, type = 'info', durationMs = 3800) {
    if (!toastContainer || !message) return;

    const toast = document.createElement('div');
    toast.className = `toast toast--${type}`;
    toast.setAttribute('role', 'status');

    const iconEl = document.createElement('i');
    iconEl.setAttribute('data-lucide', TOAST_ICONS[type] || 'info');
    iconEl.setAttribute('width', '18');
    iconEl.setAttribute('height', '18');

    const textEl = document.createElement('span');
    textEl.textContent = message;

    toast.append(iconEl, textEl);
    toastContainer.appendChild(toast);
    refreshIcons();

    window.setTimeout(() => {
        toast.style.opacity = '0';
        toast.style.transform = 'translateY(8px) scale(0.96)';
        toast.style.transition = 'opacity 0.2s ease, transform 0.2s ease';
        window.setTimeout(() => toast.remove(), 220);
    }, durationMs);
}

export function escapeHtml(value) {
    if (value === null || value === undefined) return '';
    return String(value)
        .replace(/&/g, '&amp;')
        .replace(/</g, '&lt;')
        .replace(/>/g, '&gt;')
        .replace(/"/g, '&quot;')
        .replace(/'/g, '&#39;');
}

export function sanitizeHttpUrl(url) {
    try {
        const parsed = new URL(url);
        if (parsed.protocol === 'http:' || parsed.protocol === 'https:') {
            return parsed.href;
        }
    } catch {
        // Игнорируем невалидный URL
    }
    return '#';
}

export function sanitizeHexColor(color, fallback = '#6366F1') {
    return /^#[0-9a-fA-F]{6}$/.test(color || '') ? color : fallback;
}

export function refreshIcons() {
    if (window.lucide && typeof window.lucide.createIcons === 'function') {
        window.lucide.createIcons();
    }
}

export function openModal(modalId) {
    const overlay = document.getElementById(modalId);
    if (!overlay) return;
    overlay.classList.add('is-open');
    const firstInput = overlay.querySelector('input, button:not([data-close-modal])');
    if (firstInput) {
        window.setTimeout(() => firstInput.focus(), 60);
    }
}

export function closeModal(modalId) {
    const overlay = document.getElementById(modalId);
    if (!overlay) return;
    overlay.classList.remove('is-open');
}

export function initModalCloseDelegation() {
    document.addEventListener('click', (event) => {
        const closeBtn = event.target.closest('[data-close-modal]');
        if (closeBtn) {
            closeModal(closeBtn.getAttribute('data-close-modal'));
            return;
        }

        if (event.target.classList.contains('modal-overlay') && event.target.id) {
            closeModal(event.target.id);
        }
    });

    document.addEventListener('keydown', (event) => {
        if (event.key !== 'Escape') return;
        document.querySelectorAll('.modal-overlay.is-open').forEach((modal) => {
            modal.classList.remove('is-open');
        });
    });
}