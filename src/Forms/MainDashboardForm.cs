using PlazaManagementSystem.Data;
using PlazaManagementSystem.Forms.Controls;
using PlazaManagementSystem.Services;

namespace PlazaManagementSystem.Forms
{
    public class MainDashboardForm : Form
    {
        private Panel sidebar;
        private Panel contentPanel;
        private Label lblPageTitle;
        private Button _activeButton;
        private readonly List<Button> _navButtons = new List<Button>();

        public MainDashboardForm()
        {
            InitializeLayout();
            NavigateTo("Dashboard", () => new DashboardControl());
        }

        private void InitializeLayout()
        {
            Text = $"Plaza Management System  —  {SessionManager.DisplayName} ({SessionManager.RoleName})";
            Size = new Size(1240, 760);
            MinimumSize = new Size(1060, 660);
            StartPosition = FormStartPosition.CenterScreen;
            BackColor = Theme.PageBg;

            // Left Sidebar
            sidebar = new Panel
            {
                Dock = DockStyle.Left,
                Width = 235,
                BackColor = Theme.SidebarBg
            };

            Panel brandBox = new Panel { Dock = DockStyle.Top, Height = 82, BackColor = Color.FromArgb(16, 26, 44) };
            brandBox.Controls.Add(new Label
            {
                Text = "PLAZA PMS",
                Font = new Font("Segoe UI", 15F, FontStyle.Bold),
                ForeColor = Color.White,
                Location = new Point(18, 18),
                AutoSize = true
            });
            brandBox.Controls.Add(new Label
            {
                Text = "Al-Rehman Commercial Plaza",
                Font = Theme.FontSmall,
                ForeColor = Color.FromArgb(94, 234, 212),
                Location = new Point(19, 46),
                AutoSize = true
            });

            // Bottom User & Logout Panel
            Panel userBox = new Panel { Dock = DockStyle.Bottom, Height = 104, BackColor = Color.FromArgb(16, 26, 44), Padding = new Padding(12) };
            userBox.Controls.Add(new Label
            {
                Text = SessionManager.DisplayName,
                Font = Theme.FontBodyBold,
                ForeColor = Color.White,
                Location = new Point(14, 10),
                AutoSize = true
            });
            userBox.Controls.Add(new Label
            {
                Text = $"Role: {SessionManager.RoleName}  •  OTP Verified",
                Font = new Font("Segoe UI", 8F),
                ForeColor = Color.FromArgb(94, 234, 212),
                Location = new Point(14, 30),
                AutoSize = true
            });

            Button btnChangePwd = Theme.CreateButton("Password", Theme.SidebarHover, 98, 30);
            btnChangePwd.Font = Theme.FontSmall;
            btnChangePwd.Location = new Point(14, 58);
            btnChangePwd.Click += BtnChangePassword_Click;

            Button btnLogout = Theme.CreateButton("Logout", Theme.Danger, 98, 30);
            btnLogout.Font = Theme.FontSmall;
            btnLogout.Location = new Point(120, 58);
            btnLogout.Click += (s, e) => Close();

            userBox.Controls.Add(btnChangePwd);
            userBox.Controls.Add(btnLogout);

            // Scrollable nav menu
            FlowLayoutPanel navFlow = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                FlowDirection = FlowDirection.TopDown,
                WrapContents = false,
                AutoScroll = true,
                Padding = new Padding(8, 12, 8, 12),
                BackColor = Theme.SidebarBg
            };

            // Role-Based Menu Items (Module 9 RBAC)
            AddNavButton(navFlow, "  Dashboard", "Dashboard", () => new DashboardControl(), true);
            AddNavButton(navFlow, "  Plazas, Floors & Shops", "Plazas, Floors & Shops", () => new PlazaShopControl(), SessionManager.CanManagePlazas);
            AddNavButton(navFlow, "  Tenants, Owners & Leases", "Tenants, Owners & Leases", () => new TenantLeaseControl(), SessionManager.CanManageLeases);
            AddNavButton(navFlow, "  Billing & Payments", "Billing & Payments", () => new BillingControl(), SessionManager.CanManageBilling);
            AddNavButton(navFlow, "  Staff & Availability", "Staff & Availability", () => new StaffControl(), SessionManager.CanManageStaff);
            AddNavButton(navFlow, "  Maintenance & Repairs", "Maintenance & Repairs", () => new MaintenanceControl(), SessionManager.CanManageMaintenance);
            AddNavButton(navFlow, "  Complaints & Notices", "Complaints & Notices", () => new ComplaintNoticeControl(), true);
            AddNavButton(navFlow, "  Reports & Analytics", "Reports & Analytics", () => new ReportsControl(), SessionManager.CanViewReports);
            AddNavButton(navFlow, "  User Accounts & OTP Log", "User Accounts & OTP Log", () => new UserManagementControl(), SessionManager.CanManageUsers);

            sidebar.Controls.Add(navFlow);
            sidebar.Controls.Add(userBox);
            sidebar.Controls.Add(brandBox);

            // Top Header Bar
            Panel header = new Panel
            {
                Dock = DockStyle.Top,
                Height = 58,
                BackColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle
            };

            lblPageTitle = new Label
            {
                Text = "Dashboard",
                Font = Theme.FontTitle,
                ForeColor = Theme.TextDark,
                Location = new Point(20, 14),
                AutoSize = true
            };

            Label lblDate = new Label
            {
                Text = DateTime.Now.ToString("dddd, dd MMM yyyy"),
                Font = Theme.FontBody,
                ForeColor = Theme.Muted,
                Anchor = AnchorStyles.Top | AnchorStyles.Right,
                Location = new Point(header.Width - 220, 20),
                AutoSize = true
            };
            header.Resize += (s, e) => lblDate.Left = header.Width - lblDate.Width - 22;

            header.Controls.Add(lblPageTitle);
            header.Controls.Add(lblDate);

            // Main Content Area
            contentPanel = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Theme.PageBg
            };

            Controls.Add(contentPanel);
            Controls.Add(header);
            Controls.Add(sidebar);
        }

        private void AddNavButton(FlowLayoutPanel parent, string text, string title, Func<UserControl> factory, bool allowed)
        {
            if (!allowed) return;

            Button btn = new Button
            {
                Text = text,
                Width = 216,
                Height = 42,
                TextAlign = ContentAlignment.MiddleLeft,
                FlatStyle = FlatStyle.Flat,
                BackColor = Theme.SidebarBg,
                ForeColor = Theme.SidebarText,
                Font = Theme.FontBodyBold,
                Cursor = Cursors.Hand,
                Margin = new Padding(0, 0, 0, 4)
            };
            btn.FlatAppearance.BorderSize = 0;
            btn.FlatAppearance.MouseOverBackColor = Theme.SidebarHover;
            btn.Click += (s, e) =>
            {
                SetActiveButton(btn);
                NavigateTo(title, factory);
            };

            _navButtons.Add(btn);
            parent.Controls.Add(btn);

            if (_activeButton == null)
                SetActiveButton(btn);
        }

        private void SetActiveButton(Button btn)
        {
            foreach (Button b in _navButtons)
                b.BackColor = Theme.SidebarBg;
            btn.BackColor = Theme.SidebarActive;
            _activeButton = btn;
        }

        private void NavigateTo(string title, Func<UserControl> factory)
        {
            lblPageTitle.Text = title;
            contentPanel.SuspendLayout();
            foreach (Control old in contentPanel.Controls)
                old.Dispose();
            contentPanel.Controls.Clear();

            UserControl view = factory();
            view.Dock = DockStyle.Fill;
            contentPanel.Controls.Add(view);
            contentPanel.ResumeLayout();
        }

        private void BtnChangePassword_Click(object sender, EventArgs e)
        {
            using (Form dlg = new Form())
            {
                dlg.Text = "Change My Password";
                dlg.Size = new Size(380, 230);
                dlg.StartPosition = FormStartPosition.CenterParent;
                dlg.FormBorderStyle = FormBorderStyle.FixedDialog;
                dlg.MaximizeBox = false;
                dlg.BackColor = Color.White;

                dlg.Controls.Add(new Label { Text = "New Password (min 6 chars):", Location = new Point(20, 20), AutoSize = true, Font = Theme.FontBodyBold });
                TextBox txtNew = Theme.CreateTextBox(320); txtNew.Location = new Point(20, 44); txtNew.UseSystemPasswordChar = true; dlg.Controls.Add(txtNew);

                dlg.Controls.Add(new Label { Text = "Confirm Password:", Location = new Point(20, 82), AutoSize = true, Font = Theme.FontBodyBold });
                TextBox txtConf = Theme.CreateTextBox(320); txtConf.Location = new Point(20, 106); txtConf.UseSystemPasswordChar = true; dlg.Controls.Add(txtConf);

                Button btnSave = Theme.CreateButton("Update Password", Theme.Primary, 160, 34);
                btnSave.Location = new Point(20, 144);
                btnSave.Click += (s, ev) =>
                {
                    if (!ValidationHelper.IsStrongPassword(txtNew.Text, out string msg))
                    { MessageBox.Show(msg); return; }
                    if (txtNew.Text != txtConf.Text)
                    { MessageBox.Show("Passwords do not match."); return; }

                    new AuthRepository().UpdatePassword(SessionManager.CurrentUser.UserID, txtNew.Text);
                    MessageBox.Show("Password updated successfully!", "Saved", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    dlg.Close();
                };
                dlg.Controls.Add(btnSave);
                dlg.ShowDialog(this);
            }
        }
    }
}
