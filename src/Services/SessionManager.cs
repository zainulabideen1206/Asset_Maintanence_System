using PlazaManagementSystem.Models;

namespace PlazaManagementSystem.Services
{
    // Tracks the currently logged-in user and enforces role-based access checks.
    public static class SessionManager
    {
        public static UserAccount CurrentUser { get; private set; }

        public static void StartSession(UserAccount user)
        {
            CurrentUser = user;
        }

        public static void EndSession()
        {
            CurrentUser = null;
        }

        public static bool IsLoggedIn => CurrentUser != null;

        public static bool IsAdmin => CurrentUser != null && CurrentUser.IsAdmin;
        public static bool IsAccounts => CurrentUser != null && CurrentUser.IsAccounts;
        public static bool IsMaintenance => CurrentUser != null && CurrentUser.IsMaintenance;

        public static string DisplayName => CurrentUser?.FullName ?? "Guest";
        public static string RoleName => CurrentUser?.RoleName ?? "";
        public static string Username => CurrentUser?.Username ?? "";

        public static bool CanManagePlazas => IsAdmin;
        public static bool CanManageLeases => IsAdmin || IsAccounts;
        public static bool CanManageBilling => IsAdmin || IsAccounts;
        public static bool CanManageStaff => IsAdmin || IsMaintenance;
        public static bool CanManageMaintenance => IsAdmin || IsMaintenance;
        public static bool CanManageComplaints => IsAdmin || IsMaintenance;
        public static bool CanPublishNotices => IsAdmin;
        public static bool CanManageUsers => IsAdmin;
        public static bool CanViewReports => IsAdmin || IsAccounts || IsMaintenance;
    }
}
