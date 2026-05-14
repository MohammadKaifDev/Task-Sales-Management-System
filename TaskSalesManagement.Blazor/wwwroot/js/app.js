// wwwroot/js/app.js
// JavaScript interop functions called from Blazor components.
// All functions are attached to the window object so
// they can be called via JSRuntime.InvokeVoidAsync / InvokeAsync.

// ── LOCAL STORAGE HELPERS ──────────────────────────────────────
window.localStorageHelper = {
    set: (key, value) => {
        try { localStorage.setItem(key, value); }
        catch (e) { console.error('LocalStorage set error:', e); }
    },
    get: (key) => {
        try { return localStorage.getItem(key); }
        catch (e) { console.error('LocalStorage get error:', e); return null; }
    },
    remove: (key) => {
        try { localStorage.removeItem(key); }
        catch (e) { console.error('LocalStorage remove error:', e); }
    },
    clear: () => {
        try { localStorage.clear(); }
        catch (e) { console.error('LocalStorage clear error:', e); }
    }
};

// ── UI HELPERS ────────────────────────────────────────────────
window.uiHelper = {
    // Show a Bootstrap toast notification
    showToast: (message, type = 'success') => {
        const toast = document.createElement('div');
        toast.className = `alert alert-${type} position-fixed`;
        toast.style.cssText =
            'bottom:20px;right:20px;z-index:9999;min-width:280px;' +
            'border-radius:10px;box-shadow:0 4px 12px rgba(0,0,0,0.15);';
        toast.innerHTML = message;
        document.body.appendChild(toast);
        setTimeout(() => toast.remove(), 3500);
    },

    // Scroll to top of page
    scrollToTop: () => {
        window.scrollTo({ top: 0, behavior: 'smooth' });
    },

    // Toggle sidebar on mobile
    toggleMobileSidebar: () => {
        const sidebar = document.querySelector('.sidebar');
        if (sidebar) sidebar.classList.toggle('mobile-open');
    },

    // Copy text to clipboard
    copyToClipboard: async (text) => {
        try {
            await navigator.clipboard.writeText(text);
            return true;
        } catch {
            return false;
        }
    }
};

// ── BLAZOR ERROR HANDLER ──────────────────────────────────────
window.addEventListener('unhandledrejection', event => {
    console.error('Unhandled promise rejection:', event.reason);
});

// ── PRINT HELPER ──────────────────────────────────────────────
window.printPage = () => window.print();

// ── DOWNLOAD FILE ─────────────────────────────────────────────
window.downloadFile = (filename, content, mimeType) => {
    const blob = new Blob([content], { type: mimeType });
    const url = URL.createObjectURL(blob);
    const link = document.createElement('a');
    link.href = url;
    link.download = filename;
    link.click();
    URL.revokeObjectURL(url);
};

console.log('%c Task & Sales Management System %c v1.0 ',
    'background:#4f46e5;color:white;padding:4px 8px;border-radius:4px 0 0 4px;',
    'background:#10b981;color:white;padding:4px 8px;border-radius:0 4px 4px 0;');



// Mobile sidebar toggle helper
window.uiHelper = {
    toggleMobileSidebar: function () {
        const sidebar = document.getElementById('sidebar');
        if (sidebar) {
            sidebar.classList.toggle('show');
        }
    },
    closeMobileSidebar: function () {
        const sidebar = document.getElementById('sidebar');
        if (sidebar) {
            sidebar.classList.remove('show');
        }
    }
};