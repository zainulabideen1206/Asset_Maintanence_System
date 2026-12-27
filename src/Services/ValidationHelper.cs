using System.Text.RegularExpressions;

namespace PlazaManagementSystem.Services
{
    // Simple reusable validation helpers for clean user-facing error messages.
    public static class ValidationHelper
    {
        public static bool IsValidEmail(string email)
        {
            if (string.IsNullOrWhiteSpace(email))
                return true; // optional field
            return Regex.IsMatch(email.Trim(), @"^[^@\s]+@[^@\s]+\.[^@\s]+$");
        }

        public static bool IsValidPhone(string phone)
        {
            if (string.IsNullOrWhiteSpace(phone))
                return false;
            return phone.Trim().Length >= 7;
        }

        public static bool IsPositiveDecimal(string text, out decimal value)
        {
            return decimal.TryParse(text?.Trim(), out value) && value > 0;
        }

        public static bool IsNonNegativeDecimal(string text, out decimal value)
        {
            return decimal.TryParse(text?.Trim(), out value) && value >= 0;
        }

        public static bool IsStrongPassword(string password, out string message)
        {
            if (string.IsNullOrWhiteSpace(password) || password.Length < 6)
            {
                message = "Password must be at least 6 characters long.";
                return false;
            }
            message = "";
            return true;
        }
    }
}
