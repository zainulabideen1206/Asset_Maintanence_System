using System.Net;
using System.Net.Mail;
using System.Security.Cryptography;
using PlazaManagementSystem.Data;
using PlazaManagementSystem.Models;

namespace PlazaManagementSystem.Services
{
    // Generates 6-digit OTP codes, stores them in SQL Server, and delivers via
    // Email SMTP (when configured in appsettings.json) or Demo Mode on screen.
    public class OtpService
    {
        // Simple OTP settings
        public const int ExpiryMinutes = 5;
        public const int MaxAttempts = 5;
        public const int ResendCooldownSeconds = 30;
        public const bool DemoModeShowOtpOnScreen = true;

        // Optional Email SMTP settings (enter Gmail App Password to send real emails)
        public const bool EnableEmailOtp = false;
        private const string SmtpHost = "smtp.gmail.com";
        private const int SmtpPort = 587;
        private const string SenderEmail = "rasoolhasnat866@gmail.com";
        private const string SenderAppPassword = "";
        private const string SenderName = "Al-Rehman Plaza Management";

        private readonly AuthRepository _authRepo = new AuthRepository();

        public OtpResult GenerateAndSendOtp(UserAccount user, string purpose)
        {
            string otpCode = RandomNumberGenerator.GetInt32(100000, 999999).ToString();
            DateTime expiresAt = DateTime.Now.AddMinutes(ExpiryMinutes);

            var (dbEnabled, dbSenderEmail, dbAppPassword) = _authRepo.GetEmailSettings();
            bool emailEnabled = dbEnabled || EnableEmailOtp;
            string senderEmail = !string.IsNullOrWhiteSpace(dbSenderEmail) ? dbSenderEmail : SenderEmail;
            string appPassword = !string.IsNullOrWhiteSpace(dbAppPassword) ? dbAppPassword : SenderAppPassword;

            string sentTo = !string.IsNullOrWhiteSpace(user.Email) ? user.Email : user.Phone;
            string channel = "On-Screen Demo OTP";
            string message = $"A 6-digit OTP has been generated (valid for {ExpiryMinutes} minutes).";

            // Try real SMTP email if enabled and configured
            if (emailEnabled &&
                !string.IsNullOrWhiteSpace(senderEmail) &&
                !string.IsNullOrWhiteSpace(appPassword) &&
                !string.IsNullOrWhiteSpace(user.Email))
            {
                try
                {
                    SendEmailOtp(user.Email, user.FullName, otpCode, purpose, senderEmail, appPassword);
                    channel = "Email SMTP";
                    message = $"OTP sent to {MaskEmail(user.Email)}. Valid for {ExpiryMinutes} minutes.";
                }
                catch (Exception ex)
                {
                    channel = "On-Screen Demo OTP (Email Fallback)";
                    message = $"Email delivery failed ({ex.Message}). Showing OTP in Demo Mode.";
                }
            }

            _authRepo.SaveOtp(user.UserID, otpCode, purpose, channel, sentTo, expiresAt);

            return new OtpResult
            {
                Success = true,
                Message = message,
                DeliveryChannel = channel,
                SentTo = sentTo,
                ExpiresAt = expiresAt,
                GeneratedOtpForDemo = DemoModeShowOtpOnScreen || !emailEnabled || channel.Contains("Fallback") ? otpCode : ""
            };
        }

        public void SendTestEmail(string recipientEmail, string senderEmail, string appPassword)
        {
            SendEmailOtp(recipientEmail, "Admin", "123456", "SMTP Test", senderEmail, appPassword);
        }

        public bool VerifyOtp(int userId, string enteredOtp, string purpose, out string message)
        {
            if (string.IsNullOrWhiteSpace(enteredOtp) || enteredOtp.Trim().Length != 6)
            {
                message = "Please enter the complete 6-digit OTP code.";
                return false;
            }
            return _authRepo.VerifyOtp(userId, enteredOtp.Trim(), purpose, MaxAttempts, out message);
        }

        private void SendEmailOtp(string recipientEmail, string fullName, string otpCode, string purpose, string senderEmail, string appPassword)
        {
            using (MailMessage mail = new MailMessage())
            {
                mail.From = new MailAddress(senderEmail, SenderName);
                mail.To.Add(recipientEmail);
                mail.Subject = $"Plaza Management System - Your {purpose} OTP Code";
                mail.Body =
                    $"Dear {fullName},\n\n" +
                    $"Your 6-digit One-Time Password (OTP) for {purpose} is:\n\n" +
                    $"    {otpCode}\n\n" +
                    $"This code will expire in {ExpiryMinutes} minutes.\n" +
                    $"Do not share this code with anyone.\n\n" +
                    $"Regards,\n{SenderName}";

                using (SmtpClient smtp = new SmtpClient(SmtpHost, SmtpPort))
                {
                    smtp.EnableSsl = true;
                    smtp.Credentials = new NetworkCredential(senderEmail, appPassword);
                    smtp.Timeout = 10000;
                    smtp.Send(mail);
                }
            }
        }

        public static string MaskEmail(string email)
        {
            if (string.IsNullOrWhiteSpace(email) || !email.Contains('@'))
                return email ?? "";
            string[] parts = email.Split('@');
            string name = parts[0];
            string visible = name.Length <= 2 ? name[0] + "*" : name.Substring(0, 2) + new string('*', Math.Min(5, name.Length - 2));
            return visible + "@" + parts[1];
        }
    }
}
