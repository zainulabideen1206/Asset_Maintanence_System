using System.Data;
using Microsoft.Data.SqlClient;
using PlazaManagementSystem.Models;
using PlazaManagementSystem.Services;

namespace PlazaManagementSystem.Data
{
    public class AuthRepository
    {
        public UserAccount AuthenticateCredentials(string username, string password, out string errorMessage)
        {
            errorMessage = "";
            string sql = @"
                SELECT u.UserID, u.PersonID, p.FullName, p.Email, p.Phone,
                       u.Username, u.PasswordHash, u.RoleID, r.RoleName,
                       u.IsActive, u.LastLoginAt
                FROM UserAccount u
                INNER JOIN Person p ON u.PersonID = p.PersonID
                INNER JOIN Role r ON u.RoleID = r.RoleID
                WHERE u.Username = @Username";

            DataTable dt = DbConnection.ExecuteQuery(sql, DbConnection.Param("@Username", username.Trim()));
            if (dt.Rows.Count == 0)
            {
                errorMessage = "Invalid username or password.";
                return null;
            }

            DataRow row = dt.Rows[0];
            bool isActive = Convert.ToBoolean(row["IsActive"]);
            if (!isActive)
            {
                errorMessage = "This account is deactivated. Please contact the Administrator.";
                return null;
            }

            string storedHash = row["PasswordHash"].ToString();
            if (!PasswordHelper.VerifyPassword(password, storedHash))
            {
                errorMessage = "Invalid username or password.";
                return null;
            }

            return MapUser(row);
        }

        public UserAccount FindUserForPasswordReset(string username, string email)
        {
            string sql = @"
                SELECT u.UserID, u.PersonID, p.FullName, p.Email, p.Phone,
                       u.Username, u.PasswordHash, u.RoleID, r.RoleName,
                       u.IsActive, u.LastLoginAt
                FROM UserAccount u
                INNER JOIN Person p ON u.PersonID = p.PersonID
                INNER JOIN Role r ON u.RoleID = r.RoleID
                WHERE u.Username = @Username AND LOWER(ISNULL(p.Email, '')) = LOWER(@Email) AND u.IsActive = 1";

            DataTable dt = DbConnection.ExecuteQuery(sql,
                DbConnection.Param("@Username", username.Trim()),
                DbConnection.Param("@Email", email.Trim()));

            if (dt.Rows.Count == 0) return null;
            return MapUser(dt.Rows[0]);
        }

        public void UpdateLastLogin(int userId)
        {
            DbConnection.ExecuteNonQuery(
                "UPDATE UserAccount SET LastLoginAt = GETDATE() WHERE UserID = @UserID",
                DbConnection.Param("@UserID", userId));
        }

        public void UpdatePassword(int userId, string newPlainPassword)
        {
            string hash = PasswordHelper.HashPassword(newPlainPassword);
            DbConnection.ExecuteNonQuery(
                "UPDATE UserAccount SET PasswordHash = @Hash WHERE UserID = @UserID",
                DbConnection.Param("@Hash", hash),
                DbConnection.Param("@UserID", userId));
        }

        public void SaveOtp(int userId, string otpCode, string purpose, string channel, string sentTo, DateTime expiresAt)
        {
            // Invalidate any previous unused OTPs for this user and purpose
            DbConnection.ExecuteNonQuery(
                "UPDATE OtpVerification SET IsUsed = 1 WHERE UserID = @UserID AND Purpose = @Purpose AND IsUsed = 0",
                DbConnection.Param("@UserID", userId),
                DbConnection.Param("@Purpose", purpose));

            string sql = @"
                INSERT INTO OtpVerification (UserID, OtpCode, Purpose, DeliveryChannel, SentTo, ExpiresAt, AttemptCount, IsUsed)
                VALUES (@UserID, @OtpCode, @Purpose, @Channel, @SentTo, @ExpiresAt, 0, 0)";

            DbConnection.ExecuteNonQuery(sql,
                DbConnection.Param("@UserID", userId),
                DbConnection.Param("@OtpCode", otpCode),
                DbConnection.Param("@Purpose", purpose),
                DbConnection.Param("@Channel", channel),
                DbConnection.Param("@SentTo", sentTo),
                DbConnection.Param("@ExpiresAt", expiresAt));
        }

        public bool VerifyOtp(int userId, string otpCode, string purpose, int maxAttempts, out string message)
        {
            string sql = @"
                SELECT TOP 1 OtpID, OtpCode, ExpiresAt, AttemptCount, IsUsed
                FROM OtpVerification
                WHERE UserID = @UserID AND Purpose = @Purpose
                ORDER BY OtpID DESC";

            DataTable dt = DbConnection.ExecuteQuery(sql,
                DbConnection.Param("@UserID", userId),
                DbConnection.Param("@Purpose", purpose));

            if (dt.Rows.Count == 0)
            {
                message = "No OTP request found. Please click Resend OTP.";
                return false;
            }

            DataRow row = dt.Rows[0];
            int otpId = Convert.ToInt32(row["OtpID"]);
            string savedCode = row["OtpCode"].ToString();
            DateTime expiresAt = Convert.ToDateTime(row["ExpiresAt"]);
            int attempts = Convert.ToInt32(row["AttemptCount"]);
            bool isUsed = Convert.ToBoolean(row["IsUsed"]);

            if (isUsed)
            {
                message = "This OTP has already been used. Please request a new OTP.";
                return false;
            }

            if (DateTime.Now > expiresAt)
            {
                DbConnection.ExecuteNonQuery(
                    "UPDATE OtpVerification SET IsUsed = 1 WHERE OtpID = @OtpID",
                    DbConnection.Param("@OtpID", otpId));
                message = "This OTP has expired. Please click Resend OTP.";
                return false;
            }

            if (attempts >= maxAttempts)
            {
                DbConnection.ExecuteNonQuery(
                    "UPDATE OtpVerification SET IsUsed = 1 WHERE OtpID = @OtpID",
                    DbConnection.Param("@OtpID", otpId));
                message = "Maximum verification attempts reached. Please resend a new OTP.";
                return false;
            }

            if (!string.Equals(savedCode, otpCode.Trim(), StringComparison.Ordinal))
            {
                DbConnection.ExecuteNonQuery(
                    "UPDATE OtpVerification SET AttemptCount = AttemptCount + 1 WHERE OtpID = @OtpID",
                    DbConnection.Param("@OtpID", otpId));
                int remaining = maxAttempts - (attempts + 1);
                message = $"Invalid OTP code. {remaining} attempt(s) remaining.";
                return false;
            }

            // Success! Mark OTP as used
            DbConnection.ExecuteNonQuery(
                "UPDATE OtpVerification SET IsUsed = 1 WHERE OtpID = @OtpID",
                DbConnection.Param("@OtpID", otpId));
            message = "OTP verified successfully.";
            return true;
        }

        public DataTable GetRoles()
        {
            return DbConnection.ExecuteQuery("SELECT RoleID, RoleName, Description FROM Role ORDER BY RoleID");
        }

        public DataTable GetAllUsers()
        {
            string sql = @"
                SELECT u.UserID, u.Username, p.FullName, p.Email, p.Phone,
                       r.RoleName, u.IsActive, u.CreatedAt, u.LastLoginAt,
                       u.PersonID, u.RoleID
                FROM UserAccount u
                INNER JOIN Person p ON u.PersonID = p.PersonID
                INNER JOIN Role r ON u.RoleID = r.RoleID
                ORDER BY u.UserID";
            return DbConnection.ExecuteQuery(sql);
        }

        public DataTable GetOtpAuditLog()
        {
            string sql = @"
                SELECT TOP 50 o.OtpID, u.Username, o.Purpose, o.DeliveryChannel,
                       o.SentTo, o.CreatedAt, o.ExpiresAt, o.AttemptCount,
                       CASE WHEN o.IsUsed = 1 THEN 'Used / Closed'
                            WHEN o.ExpiresAt < GETDATE() THEN 'Expired'
                            ELSE 'Active' END AS Status
                FROM OtpVerification o
                INNER JOIN UserAccount u ON o.UserID = u.UserID
                ORDER BY o.OtpID DESC";
            return DbConnection.ExecuteQuery(sql);
        }

        public DataTable GetAuditLog()
        {
            return DbConnection.ExecuteQuery("SELECT TOP 100 AuditID, TableName, ActionType, RecordID, Details, ActionDate FROM AuditLog ORDER BY AuditID DESC");
        }

        public void RegisterStandardUser(string fullName, string phone, string email, string username, string plainPassword)
        {
            object roleObj = DbConnection.ExecuteScalar("SELECT RoleID FROM Role WHERE RoleName = 'User'");
            int roleId = roleObj == null || roleObj == DBNull.Value ? 4 : Convert.ToInt32(roleObj);
            CreateUser(fullName, phone, email, username, plainPassword, roleId);
        }

        public (bool enabled, string senderEmail, string appPassword) GetEmailSettings()
        {
            DataTable dt = DbConnection.ExecuteQuery("SELECT SettingKey, SettingValue FROM SystemSettings");
            bool enabled = false;
            string email = "rasoolhasnat866@gmail.com";
            string appPwd = "";
            foreach (DataRow r in dt.Rows)
            {
                string key = r["SettingKey"].ToString();
                string val = r["SettingValue"].ToString();
                if (key == "EmailOtpEnabled") enabled = val == "1" || val.Equals("true", StringComparison.OrdinalIgnoreCase);
                else if (key == "SenderEmail") email = val;
                else if (key == "SenderAppPassword") appPwd = val;
            }
            return (enabled, email, appPwd);
        }

        public void SaveEmailSettings(bool enabled, string senderEmail, string appPassword)
        {
            SaveSetting("EmailOtpEnabled", enabled ? "1" : "0");
            SaveSetting("SenderEmail", senderEmail?.Trim() ?? "");
            SaveSetting("SenderAppPassword", appPassword?.Trim() ?? "");
        }

        private void SaveSetting(string key, string value)
        {
            int updated = DbConnection.ExecuteNonQuery(
                "UPDATE SystemSettings SET SettingValue = @Val WHERE SettingKey = @Key",
                DbConnection.Param("@Val", value),
                DbConnection.Param("@Key", key));
            if (updated == 0)
            {
                DbConnection.ExecuteNonQuery(
                    "INSERT INTO SystemSettings (SettingKey, SettingValue) VALUES (@Key, @Val)",
                    DbConnection.Param("@Key", key),
                    DbConnection.Param("@Val", value));
            }
        }

        public void CreateUser(string fullName, string phone, string email, string username, string plainPassword, int roleId)
        {
            string hash = PasswordHelper.HashPassword(plainPassword);
            using (SqlConnection con = DbConnection.GetConnection())
            {
                con.Open();
                using (SqlTransaction tx = con.BeginTransaction())
                {
                    try
                    {
                        int personId;
                        using (SqlCommand cmdP = new SqlCommand(
                            "INSERT INTO Person (FullName, Phone, Email, IsActive) OUTPUT INSERTED.PersonID VALUES (@Name, @Phone, @Email, 1)", con, tx))
                        {
                            cmdP.Parameters.AddWithValue("@Name", fullName.Trim());
                            cmdP.Parameters.AddWithValue("@Phone", phone.Trim());
                            cmdP.Parameters.AddWithValue("@Email", string.IsNullOrWhiteSpace(email) ? DBNull.Value : email.Trim());
                            personId = Convert.ToInt32(cmdP.ExecuteScalar());
                        }

                        using (SqlCommand cmdU = new SqlCommand(
                            "INSERT INTO UserAccount (PersonID, Username, PasswordHash, RoleID, IsActive) VALUES (@PersonID, @Username, @Hash, @RoleID, 1)", con, tx))
                        {
                            cmdU.Parameters.AddWithValue("@PersonID", personId);
                            cmdU.Parameters.AddWithValue("@Username", username.Trim());
                            cmdU.Parameters.AddWithValue("@Hash", hash);
                            cmdU.Parameters.AddWithValue("@RoleID", roleId);
                            cmdU.ExecuteNonQuery();
                        }

                        tx.Commit();
                    }
                    catch
                    {
                        tx.Rollback();
                        throw;
                    }
                }
            }
        }

        public void UpdateUser(int userId, int personId, string fullName, string phone, string email, int roleId, bool isActive)
        {
            using (SqlConnection con = DbConnection.GetConnection())
            {
                con.Open();
                using (SqlTransaction tx = con.BeginTransaction())
                {
                    try
                    {
                        using (SqlCommand cmdP = new SqlCommand(
                            "UPDATE Person SET FullName = @Name, Phone = @Phone, Email = @Email WHERE PersonID = @PersonID", con, tx))
                        {
                            cmdP.Parameters.AddWithValue("@Name", fullName.Trim());
                            cmdP.Parameters.AddWithValue("@Phone", phone.Trim());
                            cmdP.Parameters.AddWithValue("@Email", string.IsNullOrWhiteSpace(email) ? DBNull.Value : email.Trim());
                            cmdP.Parameters.AddWithValue("@PersonID", personId);
                            cmdP.ExecuteNonQuery();
                        }

                        using (SqlCommand cmdU = new SqlCommand(
                            "UPDATE UserAccount SET RoleID = @RoleID, IsActive = @Active WHERE UserID = @UserID", con, tx))
                        {
                            cmdU.Parameters.AddWithValue("@RoleID", roleId);
                            cmdU.Parameters.AddWithValue("@Active", isActive);
                            cmdU.Parameters.AddWithValue("@UserID", userId);
                            cmdU.ExecuteNonQuery();
                        }

                        tx.Commit();
                    }
                    catch
                    {
                        tx.Rollback();
                        throw;
                    }
                }
            }
        }

        private UserAccount MapUser(DataRow row)
        {
            return new UserAccount
            {
                UserID = Convert.ToInt32(row["UserID"]),
                PersonID = Convert.ToInt32(row["PersonID"]),
                FullName = row["FullName"].ToString(),
                Email = row["Email"] == DBNull.Value ? "" : row["Email"].ToString(),
                Phone = row["Phone"].ToString(),
                Username = row["Username"].ToString(),
                PasswordHash = row["PasswordHash"].ToString(),
                RoleID = Convert.ToInt32(row["RoleID"]),
                RoleName = row["RoleName"].ToString(),
                IsActive = Convert.ToBoolean(row["IsActive"]),
                LastLoginAt = row["LastLoginAt"] == DBNull.Value ? null : Convert.ToDateTime(row["LastLoginAt"])
            };
        }
    }
}
