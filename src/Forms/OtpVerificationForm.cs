using PlazaManagementSystem.Data;
using PlazaManagementSystem.Models;
using PlazaManagementSystem.Services;

namespace PlazaManagementSystem.Forms
{
    public class OtpVerificationForm : Form
    {
        private readonly UserAccount _user;
        private readonly string _purpose;
        private readonly OtpService _otpService = new OtpService();

        private OtpResult _currentOtp;
        private int _resendCooldown;

        private TextBox txtOtp;
        private Label lblTimer;
        private Label lblMessage;
        private Label lblDemoCode;
        private Panel demoBanner;
        private Button btnVerify;
        private Button btnResend;
        private System.Windows.Forms.Timer countdownTimer;

        public OtpVerificationForm(UserAccount user, string purpose, OtpResult initialOtp)
        {
            _user = user;
            _purpose = purpose;
            _currentOtp = initialOtp;
            _resendCooldown = OtpService.ResendCooldownSeconds;

            InitializeLayout();
            ApplyOtpDisplay(initialOtp);
            countdownTimer.Start();
        }

        private void InitializeLayout()
        {
            Text = $"OTP Verification - {_purpose}";
            Size = new Size(460, 420);
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            BackColor = Color.White;

            Panel topBar = new Panel
            {
                Dock = DockStyle.Top,
                Height = 68,
                BackColor = Theme.SidebarBg
            };

            Label lblTitle = new Label
            {
                Text = "Two-Factor OTP Verification",
                Font = new Font("Segoe UI", 14F, FontStyle.Bold),
                ForeColor = Color.White,
                Location = new Point(22, 12),
                AutoSize = true
            };

            Label lblSub = new Label
            {
                Text = $"Account: {_user.Username} ({_user.RoleName})  •  Purpose: {_purpose}",
                Font = Theme.FontSmall,
                ForeColor = Color.FromArgb(148, 163, 184),
                Location = new Point(24, 41),
                AutoSize = true
            };
            topBar.Controls.Add(lblSub);
            topBar.Controls.Add(lblTitle);

            Label lblInfo = new Label
            {
                Text = "Enter the 6-digit One-Time Password (OTP) to continue:",
                Font = Theme.FontBody,
                ForeColor = Theme.TextDark,
                Location = new Point(26, 86),
                Size = new Size(400, 24)
            };

            txtOtp = new TextBox
            {
                Location = new Point(26, 118),
                Width = 392,
                Font = new Font("Consolas", 22F, FontStyle.Bold),
                TextAlign = HorizontalAlignment.Center,
                MaxLength = 6,
                BorderStyle = BorderStyle.FixedSingle
            };
            txtOtp.KeyPress += (s, e) =>
            {
                if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
                    e.Handled = true;
            };

            lblTimer = new Label
            {
                Text = "Expires in: 05:00",
                Font = Theme.FontBodyBold,
                ForeColor = Theme.PrimaryDark,
                Location = new Point(26, 168),
                AutoSize = true
            };

            // Demo OTP notification card (shown when SMTP email is disabled or DemoMode enabled)
            demoBanner = new Panel
            {
                Location = new Point(26, 198),
                Size = new Size(392, 62),
                BackColor = Color.FromArgb(240, 253, 250),
                BorderStyle = BorderStyle.FixedSingle
            };

            Label lblDemoHdr = new Label
            {
                Text = "DEMO / LAB OTP DELIVERY (In production sent via Email/SMS):",
                Font = new Font("Segoe UI", 7.8F, FontStyle.Bold),
                ForeColor = Theme.PrimaryDark,
                Location = new Point(10, 8),
                AutoSize = true
            };

            lblDemoCode = new Label
            {
                Text = "Your OTP Code: ------",
                Font = new Font("Consolas", 13F, FontStyle.Bold),
                ForeColor = Theme.SidebarBg,
                Location = new Point(10, 28),
                AutoSize = true
            };
            demoBanner.Controls.Add(lblDemoCode);
            demoBanner.Controls.Add(lblDemoHdr);

            lblMessage = new Label
            {
                Text = "",
                Font = Theme.FontSmall,
                ForeColor = Theme.Danger,
                Location = new Point(26, 268),
                Size = new Size(392, 34)
            };

            btnVerify = Theme.CreateButton("Verify OTP", Theme.Primary, 190, 40);
            btnVerify.Location = new Point(26, 314);
            btnVerify.Click += BtnVerify_Click;

            btnResend = Theme.CreateButton("Resend OTP (30s)", Theme.AccentBlue, 190, 40);
            btnResend.Location = new Point(228, 314);
            btnResend.Enabled = false;
            btnResend.Click += BtnResend_Click;

            Controls.Add(btnResend);
            Controls.Add(btnVerify);
            Controls.Add(lblMessage);
            Controls.Add(demoBanner);
            Controls.Add(lblTimer);
            Controls.Add(txtOtp);
            Controls.Add(lblInfo);
            Controls.Add(topBar);

            AcceptButton = btnVerify;

            countdownTimer = new System.Windows.Forms.Timer { Interval = 1000 };
            countdownTimer.Tick += CountdownTimer_Tick;

            FormClosed += (s, e) => countdownTimer.Stop();
        }

        private void ApplyOtpDisplay(OtpResult otp)
        {
            _currentOtp = otp;
            if (!string.IsNullOrEmpty(otp.GeneratedOtpForDemo))
            {
                demoBanner.Visible = true;
                lblDemoCode.Text = $"Your OTP Code:  {otp.GeneratedOtpForDemo}";
            }
            else
            {
                demoBanner.Visible = true;
                lblDemoCode.Text = $"Sent to {OtpService.MaskEmail(otp.SentTo)}";
            }
            lblMessage.ForeColor = Theme.Muted;
            lblMessage.Text = otp.Message;
        }

        private void CountdownTimer_Tick(object sender, EventArgs e)
        {
            TimeSpan remaining = _currentOtp.ExpiresAt - DateTime.Now;
            if (remaining.TotalSeconds <= 0)
            {
                lblTimer.Text = "OTP Expired — click Resend OTP.";
                lblTimer.ForeColor = Theme.Danger;
                btnVerify.Enabled = false;
            }
            else
            {
                lblTimer.Text = $"Expires in: {remaining.Minutes:D2}:{remaining.Seconds:D2}";
                lblTimer.ForeColor = remaining.TotalSeconds < 60 ? Theme.Warning : Theme.PrimaryDark;
            }

            if (_resendCooldown > 0)
            {
                _resendCooldown--;
                btnResend.Enabled = false;
                btnResend.Text = $"Resend OTP ({_resendCooldown}s)";
            }
            else
            {
                btnResend.Enabled = true;
                btnResend.Text = "Resend OTP";
            }
        }

        private void BtnVerify_Click(object sender, EventArgs e)
        {
            if (_otpService.VerifyOtp(_user.UserID, txtOtp.Text, _purpose, out string msg))
            {
                countdownTimer.Stop();
                DialogResult = DialogResult.OK;
                Close();
            }
            else
            {
                lblMessage.ForeColor = Theme.Danger;
                lblMessage.Text = msg;
                txtOtp.SelectAll();
                txtOtp.Focus();
            }
        }

        private void BtnResend_Click(object sender, EventArgs e)
        {
            try
            {
                OtpResult newOtp = _otpService.GenerateAndSendOtp(_user, _purpose);
                _resendCooldown = OtpService.ResendCooldownSeconds;
                btnVerify.Enabled = true;
                txtOtp.Clear();
                txtOtp.Focus();
                ApplyOtpDisplay(newOtp);
            }
            catch (Exception ex)
            {
                lblMessage.ForeColor = Theme.Danger;
                lblMessage.Text = "Failed to resend OTP: " + ex.Message;
            }
        }
    }
}
