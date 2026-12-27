using PlazaManagementSystem.Data;
using PlazaManagementSystem.Services;

namespace PlazaManagementSystem.Forms
{
    public class RegisterUserForm : Form
    {
        private readonly AuthRepository _repo = new AuthRepository();
        private TextBox txtName, txtPhone, txtEmail, txtUsername, txtPassword, txtConfirm;
        private Label lblStatus;
        public string RegisteredUsername { get; private set; } = "";

        public RegisterUserForm()
        {
            InitializeLayout();
        }

        private void InitializeLayout()
        {
            Text = "Register New User Account";
            Size = new Size(440, 490);
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            BackColor = Color.White;

            Panel hdr = new Panel { Dock = DockStyle.Top, Height = 56, BackColor = Theme.SidebarBg };
            hdr.Controls.Add(new Label
            {
                Text = "Create User Account (User Panel)",
                Font = new Font("Segoe UI", 13F, FontStyle.Bold),
                ForeColor = Color.White,
                Location = new Point(20, 15),
                AutoSize = true
            });
            Controls.Add(hdr);

            int y = 72;
            txtName = AddField("Full Name *", ref y);
            txtPhone = AddField("Phone *", ref y);
            txtEmail = AddField("Email (for 2FA OTP) *", ref y);
            txtUsername = AddField("Username *", ref y);
            txtPassword = AddField("Password (min 6 chars) *", ref y, isPass: true);
            txtConfirm = AddField("Confirm Password *", ref y, isPass: true);

            Button btnReg = Theme.CreateButton("Register Account", Theme.Primary, 372, 38);
            btnReg.Location = new Point(24, y + 4);
            btnReg.Click += BtnReg_Click;
            Controls.Add(btnReg);

            lblStatus = new Label { Location = new Point(24, y + 48), Size = new Size(372, 32), Font = Theme.FontSmall, ForeColor = Theme.Danger };
            Controls.Add(lblStatus);
        }

        private TextBox AddField(string label, ref int y, bool isPass = false)
        {
            Controls.Add(new Label { Text = label, Font = Theme.FontBodyBold, Location = new Point(24, y), AutoSize = true });
            TextBox tb = Theme.CreateTextBox(372);
            tb.Location = new Point(24, y + 20);
            if (isPass) tb.UseSystemPasswordChar = true;
            Controls.Add(tb);
            y += 52;
            return tb;
        }

        private void BtnReg_Click(object sender, EventArgs e)
        {
            lblStatus.Text = "";
            if (string.IsNullOrWhiteSpace(txtName.Text) || !ValidationHelper.IsValidPhone(txtPhone.Text) ||
                string.IsNullOrWhiteSpace(txtEmail.Text) || !ValidationHelper.IsValidEmail(txtEmail.Text) ||
                string.IsNullOrWhiteSpace(txtUsername.Text))
            {
                lblStatus.Text = "Please fill in valid name, phone, email, and username.";
                return;
            }
            if (!ValidationHelper.IsStrongPassword(txtPassword.Text, out string msg)) { lblStatus.Text = msg; return; }
            if (txtPassword.Text != txtConfirm.Text) { lblStatus.Text = "Passwords do not match."; return; }

            try
            {
                _repo.RegisterStandardUser(txtName.Text, txtPhone.Text, txtEmail.Text, txtUsername.Text, txtPassword.Text);
                RegisteredUsername = txtUsername.Text.Trim();
                MessageBox.Show("Account registered and saved in SQL Server! You can now sign in with your credentials and 2FA OTP.",
                    "Registration Complete", MessageBoxButtons.OK, MessageBoxIcon.Information);
                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex)
            {
                lblStatus.Text = ex.Message;
            }
        }
    }
}
