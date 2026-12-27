using PlazaManagementSystem.Data;
using PlazaManagementSystem.Models;
using PlazaManagementSystem.Services;

namespace PlazaManagementSystem.Forms
{
    public class ForgotPasswordForm : Form
    {
        private readonly AuthRepository _authRepo = new AuthRepository();
        private readonly OtpService _otpService = new OtpService();

        private TextBox txtUsername;
        private TextBox txtEmail;
        private TextBox txtNewPassword;
        private TextBox txtConfirmPassword;
        private Button btnSendOtp;
        private Label lblStatus;
        private UserAccount _verifiedUser;

        public ForgotPasswordForm()
        {
            InitializeLayout();
        }

        private void InitializeLayout()
        {
            Text = "Reset Password via OTP";
            Size = new Size(440, 410);
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            BackColor = Color.White;

            Panel header = new Panel { Dock = DockStyle.Top, Height = 58, BackColor = Theme.SidebarBg };
            header.Controls.Add(new Label
            {
                Text = "Forgot Password - OTP Recovery",
                Font = new Font("Segoe UI", 13F, FontStyle.Bold),
                ForeColor = Color.White,
                Location = new Point(20, 17),
                AutoSize = true
            });

            int y = 78;
            Controls.Add(header);

            Controls.Add(new Label { Text = "Username", Font = Theme.FontBodyBold, Location = new Point(24, y), AutoSize = true });
            txtUsername = Theme.CreateTextBox(372);
            txtUsername.Location = new Point(24, y + 22);
            Controls.Add(txtUsername);

            y += 58;
            Controls.Add(new Label { Text = "Registered Email", Font = Theme.FontBodyBold, Location = new Point(24, y), AutoSize = true });
            txtEmail = Theme.CreateTextBox(372);
            txtEmail.Location = new Point(24, y + 22);
            Controls.Add(txtEmail);

            y += 58;
            Controls.Add(new Label { Text = "New Password (min 6 chars)", Font = Theme.FontBodyBold, Location = new Point(24, y), AutoSize = true });
            txtNewPassword = Theme.CreateTextBox(372);
            txtNewPassword.Location = new Point(24, y + 22);
            txtNewPassword.UseSystemPasswordChar = true;
            Controls.Add(txtNewPassword);

            y += 58;
            Controls.Add(new Label { Text = "Confirm New Password", Font = Theme.FontBodyBold, Location = new Point(24, y), AutoSize = true });
            txtConfirmPassword = Theme.CreateTextBox(372);
            txtConfirmPassword.Location = new Point(24, y + 22);
            txtConfirmPassword.UseSystemPasswordChar = true;
            Controls.Add(txtConfirmPassword);

            btnSendOtp = Theme.CreateButton("Send OTP & Reset Password", Theme.Primary, 372, 38);
            btnSendOtp.Location = new Point(24, y + 60);
            btnSendOtp.Click += BtnReset_Click;
            Controls.Add(btnSendOtp);

            lblStatus = new Label
            {
                Location = new Point(24, y + 104),
                Size = new Size(372, 36),
                Font = Theme.FontSmall,
                ForeColor = Theme.Danger
            };
            Controls.Add(lblStatus);
        }

        private void BtnReset_Click(object sender, EventArgs e)
        {
            lblStatus.Text = "";
            string username = txtUsername.Text.Trim();
            string email = txtEmail.Text.Trim();
            string newPass = txtNewPassword.Text;
            string confirm = txtConfirmPassword.Text;

            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(email))
            {
                lblStatus.Text = "Please enter both username and registered email.";
                return;
            }
            if (!ValidationHelper.IsStrongPassword(newPass, out string passMsg))
            {
                lblStatus.Text = passMsg;
                return;
            }
            if (newPass != confirm)
            {
                lblStatus.Text = "Passwords do not match.";
                return;
            }

            try
            {
                _verifiedUser = _authRepo.FindUserForPasswordReset(username, email);
                if (_verifiedUser == null)
                {
                    lblStatus.Text = "No active account matches that username and email.";
                    return;
                }

                OtpResult otp = _otpService.GenerateAndSendOtp(_verifiedUser, "PasswordReset");
                using (OtpVerificationForm otpForm = new OtpVerificationForm(_verifiedUser, "PasswordReset", otp))
                {
                    if (otpForm.ShowDialog(this) == DialogResult.OK)
                    {
                        _authRepo.UpdatePassword(_verifiedUser.UserID, newPass);
                        MessageBox.Show("Password reset successfully! You can now log in with your new password.",
                            "Password Updated", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        Close();
                    }
                }
            }
            catch (Exception ex)
            {
                lblStatus.Text = "Error: " + ex.Message;
            }
        }
    }
}
