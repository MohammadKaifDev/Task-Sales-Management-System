// State/AppState.cs
// Centralized application state shared across all Blazor components.
// Registered as Scoped — one instance per user SignalR circuit.
//
// Components subscribe to OnChange event to re-render
// when state changes (e.g. user logs in, loading changes).

using TaskSalesManagement.Blazor.Models.Auth;

namespace TaskSalesManagement.Blazor.State
{
    public class AppState
    {
        // ─────────────────────────────────────────────
        // CURRENT USER
        // Set after successful login
        // ─────────────────────────────────────────────
        private CurrentUser? _currentUser;
        public CurrentUser? CurrentUser
        {
            get => _currentUser;
            set
            {
                _currentUser = value;
                NotifyStateChanged();
            }
        }

        // ─────────────────────────────────────────────
        // GLOBAL LOADING STATE
        // ─────────────────────────────────────────────
        private bool _isLoading;
        public bool IsLoading
        {
            get => _isLoading;
            set
            {
                _isLoading = value;
                NotifyStateChanged();
            }
        }

        // ─────────────────────────────────────────────
        // SIDEBAR COLLAPSED STATE
        // Persisted for UI layout
        // ─────────────────────────────────────────────
        private bool _sidebarCollapsed;
        public bool SidebarCollapsed
        {
            get => _sidebarCollapsed;
            set
            {
                _sidebarCollapsed = value;
                NotifyStateChanged();
            }
        }

        // ─────────────────────────────────────────────
        // GLOBAL ALERT / MESSAGE
        // ─────────────────────────────────────────────
        public string? AlertMessage { get; private set; }
        public string AlertType { get; private set; } = "info";
        public bool ShowAlert { get; private set; }

        public void SetAlert(string message, string type = "success")
        {
            AlertMessage = message;
            AlertType = type;
            ShowAlert = true;
            NotifyStateChanged();
        }

        public void ClearAlert()
        {
            AlertMessage = null;
            ShowAlert = false;
            NotifyStateChanged();
        }

        // ─────────────────────────────────────────────
        // HELPERS
        // ─────────────────────────────────────────────
        public bool IsAuthenticated => CurrentUser != null;
        public bool IsAdmin => CurrentUser?.IsAdmin ?? false;
        public bool IsUser => CurrentUser?.IsUser ?? false;

        // ─────────────────────────────────────────────
        // CHANGE NOTIFICATION
        // Components subscribe to re-render on state change
        // ─────────────────────────────────────────────
        public event Action? OnChange;

        public void NotifyStateChanged() => OnChange?.Invoke();
    }
}