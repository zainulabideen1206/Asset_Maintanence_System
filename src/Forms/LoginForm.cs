using PlazaManagementSystem.Data;
using PlazaManagementSystem.Models;
using PlazaManagementSystem.Services;

namespace PlazaManagementSystem.Forms
{
    public class LoginForm : Form
    {
        private readonly AuthRepository _authRepo = new AuthRepository();
        private readonly OtpService _otpService = new OtpService();

        private TextBox txtUsername;
        private TextBox txtPassword;
        private CheckBox chkShowPass;
        private Button btnLogin;
        private Label lblStatus;

        public LoginForm()
        {
            InitializeLayout();
        }

        private void InitializeLayout()
        {
            Text = "Plaza Management System - Secure Login";
            Size = new Size(820, 500);
            StartPosition = FormStartPosition.CenterScreen;
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            BackColor = Color.White;

            // Left Branding Panel
            Panel leftPanel = new Panel
            {
                Dock = DockStyle.Left,
                Width = 360,
                BackColor = Theme.SidebarBg,
                Padding = new Padding(32)
            };

            Label lblBadge = new Label
            {
                Text = "UET LAHORE  •  OOP & DB LAB PROJECT",
                Font = new Font("Segoe UI", 8.2F, FontStyle.Bold),
                ForeColor = Color.FromArgb(94, 234, 212),
                Location = new Point(32, 42),
                AutoSize = true
            };

            Label lblBrand = new Label
            {
                Text = "Plaza Management\nSystem",
                Font = new Font("Segoe UI", 22F, FontStyle.Bold),
                ForeColor = Color.White,
                Location = new Point(30, 74),
                AutoSize = true
            };

            Label lblDesc = new Label
            {
                Text = "Centralized management for commercial plazas, floors, shops, tenants, leases, billing, repairs, staff schedules, notices, and 2FA OTP security.",
                Font = new Font("Segoe UI", 9.5F),
                ForeColor = Color.FromArgb(203, 213, 225),
                Location = new Point(32, 170),
                Size = new Size(295, 76)
            };

            Panel securityBox = new Panel
            {
                Location = new Point(32, 275),
                Size = new Size(295, 126),
                BackColor = Color.FromArgb(30, 48, 77),
                Padding = new Padding(12)
            };

            Label lblSecTitle = new Label
            {
                Text = "SECURITY & ACCESS CONTROL",
                Font = new Font("Segoe UI", 8.2F, FontStyle.Bold),
                ForeColor = Color.FromArgb(94, 234, 212),
                Location = new Point(12, 12),
                AutoSize = true
            };

            Label lblSecText = new Label
            {
                Text = "• Salted SHA-256 Password Hashing\n" +
                       "• 6-Digit Two-Factor OTP (5-Min Expiry)\n" +
                       "• Separate Admin & User Panels\n" +
                       "• OTP Audit Log & SQL Transactions",
                Font = new Font("Segoe UI", 8.8F),
                ForeColor = Color.White,
                Location = new Point(12, 36),
                Size = new Size(275, 84)
            };

            securityBox.Controls.Add(lblSecText);
            securityBox.Controls.Add(lblSecTitle);

            Label lblTeam = new Label
            {
                Text = "Institute of Data Science • Session 2026",
                Font = new Font("Segoe UI", 8F),
                ForeColor = Color.FromArgb(148, 163, 184),
                Location = new Point(32, 425),
                AutoSize = true
            };

            leftPanel.Controls.Add(lblTeam);
            leftPanel.Controls.Add(securityBox);
            leftPanel.Controls.Add(lblDesc);
            leftPanel.Controls.Add(lblBrand);
            leftPanel.Controls.Add(lblBadge);

            // Right Form Panel
            Panel rightPanel = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.White,
                Padding = new Padding(44, 52, 44, 40)
            };

            Label lblSignIn = new Label
            {
                Text = "Sign In",
                Font = new Font("Segoe UI", 20F, FontStyle.Bold),
                ForeColor = Theme.TextDark,
                Location = new Point(48, 56),
                AutoSize = true
            };

            Label lblSub = new Label
            {
                Text = "Step 1 of 2: Enter your credentials to receive a 6-digit OTP.",
                Font = Theme.FontBody,
                ForeColor = Theme.Muted,
                Location = new Point(50, 98),
                Size = new Size(360, 22)
            };

            Label lblUser = new Label
            {
                Text = "Username",
                Font = Theme.FontBodyBold,
                ForeColor = Theme.TextDark,
                Location = new Point(50, 146),
                AutoSize = true
            };

            txtUsername = new TextBox
            {
                Location = new Point(50, 170),
                Width = 340,
                Font = new Font("Segoe UI", 11F),
                BorderStyle = BorderStyle.FixedSingle,
                PlaceholderText = "Enter your username"
            };

            Label lblPass = new Label
            {
                Text = "Password",
                Font = Theme.FontBodyBold,
                ForeColor = Theme.TextDark,
                Location = new Point(50, 218),
                AutoSize = true
            };

            txtPassword = new TextBox
            {
                Location = new Point(50, 242),
                Width = 340,
                Font = new Font("Segoe UI", 11F),
                BorderStyle = BorderStyle.FixedSingle,
                UseSystemPasswordChar = true
            };

            chkShowPass = new CheckBox
            {
                Text = "Show password",
                Font = Theme.FontSmall,
                ForeColor = Theme.Muted,
                Location = new Point(50, 276),
                AutoSize = true
            };
            chkShowPass.CheckedChanged += (s, e) => txtPassword.UseSystemPasswordChar = !chkShowPass.Checked;

            LinkLabel lnkForgot = new LinkLabel
            {
                Text = "Forgot Password? (Reset via OTP)",
                Font = Theme.FontSmall,
                LinkColor = Theme.AccentBlue,
                Location = new Point(208, 277),
                AutoSize = true
            };
            lnkForgot.LinkClicked += (s, e) =>
            {
                using (ForgotPasswordForm fpf = new ForgotPasswordForm())
                {
                    fpf.ShowDialog(this);
                }
            };

            btnLogin = Theme.CreateButton("Sign In & Verify OTP  →", Theme.Primary, 215, 42);
            btnLogin.Location = new Point(50, 314);
            btnLogin.Click += BtnLogin_Click;

            Button btnSignUp = Theme.CreateButton("Sign Up", Theme.AccentBlue, 115, 42);
            btnSignUp.Location = new Point(275, 314);
            btnSignUp.Click += (s, e) =>
            {
                using (RegisterUserForm rf = new RegisterUserForm())
                {
                    if (rf.ShowDialog(this) == DialogResult.OK && !string.IsNullOrWhiteSpace(rf.RegisteredUsername))
                    {
                        txtUsername.Text = rf.RegisteredUsername;
                        txtPassword.Clear();
                        txtPassword.Focus();
                    }
                }
            };

            lblStatus = new Label
            {
                Text = "",
                Font = Theme.FontSmall,
                ForeColor = Theme.Danger,
                Location = new Point(50, 372),
                Size = new Size(340, 40)
            };

            Label lblSecurity = new Label
            {
                Text = "Passwords protected with salted SHA-256 hashing + 2FA OTP.",
                Font = new Font("Segoe UI", 8F),
                ForeColor = Theme.Muted,
                Location = new Point(50, 424),
                AutoSize = true
            };

            rightPanel.Controls.Add(lblSecurity);
            rightPanel.Controls.Add(lblStatus);
            rightPanel.Controls.Add(btnSignUp);
            rightPanel.Controls.Add(btnLogin);
            rightPanel.Controls.Add(lnkForgot);
            rightPanel.Controls.Add(chkShowPass);
            rightPanel.Controls.Add(txtPassword);
            rightPanel.Controls.Add(lblPass);
            rightPanel.Controls.Add(txtUsername);
            rightPanel.Controls.Add(lblUser);
            rightPanel.Controls.Add(lblSub);
            rightPanel.Controls.Add(lblSignIn);

            Controls.Add(rightPanel);
            Controls.Add(leftPanel);

            AcceptButton = btnLogin;
        }

        private void BtnLogin_Click(object sender, EventArgs e)
        {
            lblStatus.Text = "";
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text;

            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
            {
                lblStatus.Text = "Please enter both username and password.";
                return;
            }

            try
            {
                Cursor = Cursors.WaitCursor;
                btnLogin.Enabled = false;

                UserAccount user = _authRepo.AuthenticateCredentials(username, password, out string error);
                if (user == null)
                {
                    lblStatus.Text = error;
                    return;
                }

                // Step 2: Generate & send 6-digit OTP
                OtpResult otpResult = _otpService.GenerateAndSendOtp(user, "Login");
                using (OtpVerificationForm otpForm = new OtpVerificationForm(user, "Login", otpResult))
                {
                    if (otpForm.ShowDialog(this) == DialogResult.OK)
                    {
                        _authRepo.UpdateLastLogin(user.UserID);
                        SessionManager.StartSession(user);

                        Hide();
                        if (SessionManager.IsAdmin)
                        {
                            using (AdminDashboardForm adminPanel = new AdminDashboardForm())
                                adminPanel.ShowDialog();
                        }
                        else
                        {
                            using (UserPortalForm userPanel = new UserPortalForm())
                                userPanel.ShowDialog();
                        }

                        // Returned from logout
                        SessionManager.EndSession();
                        txtPassword.Clear();
                        Show();
                        txtPassword.Focus();
                    }
                }
            }
            catch (Exception ex)
            {
                lblStatus.Text = "Database error: " + ex.Message;
            }
            finally
            {
                btnLogin.Enabled = true;
                Cursor = Cursors.Default;
            }
        }
    }
}
