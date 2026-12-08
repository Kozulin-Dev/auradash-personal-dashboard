const STORAGE_KEY = 'auradash_theme';

export function initTheme() {
    const toggleBtn = document.getElementById('btn-theme-toggle');
    const saved = localStorage.getItem(STORAGE_KEY);
    const systemPrefersLight = window.matchMedia('(prefers-color-scheme: light)');

    const initialTheme = saved || (systemPrefersLight.matches ? 'light' : 'dark');
    applyTheme(initialTheme, toggleBtn);

    if (toggleBtn) {
        toggleBtn.addEventListener('click', () => {
            const current = document.documentElement.getAttribute('data-theme') === 'light' ? 'light' : 'dark';
            const next = current === 'light' ? 'dark' : 'light';
            localStorage.setItem(STORAGE_KEY, next);
            applyTheme(next, toggleBtn);
        });
    }

    systemPrefersLight.addEventListener('change', (e) => {
        if (!localStorage.getItem(STORAGE_KEY)) {
            applyTheme(e.matches ? 'light' : 'dark', toggleBtn);
        }
    });
}

function applyTheme(theme, toggleBtn) {
    if (theme === 'light') {
        document.documentElement.setAttribute('data-theme', 'light');
    } else {
        document.documentElement.removeAttribute('data-theme');
    }

    if (toggleBtn) {
        toggleBtn.setAttribute('aria-pressed', theme === 'light' ? 'true' : 'false');
    }
}