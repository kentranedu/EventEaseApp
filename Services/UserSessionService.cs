using System;

namespace EventEase_app.Services
{
    public class UserSessionService
    {
        public string CurrentUserName { get; private set; } = string.Empty;

        public bool IsLoggedIn => !string.IsNullOrWhiteSpace(CurrentUserName);

        public event Action? OnChange;

        public void Login(string userName)
        {
            CurrentUserName = userName ?? string.Empty;
            OnChange?.Invoke();
        }

        public void Logout()
        {
            CurrentUserName = string.Empty;
            OnChange?.Invoke();
        }
    }
}
