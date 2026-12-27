using System.Data;
using PlazaManagementSystem.Data;
using PlazaManagementSystem.Forms.Controls;
using PlazaManagementSystem.Services;

namespace PlazaManagementSystem.Forms
{
    // Separate User Panel for non-Admin users (Tenant/User, Accounts, Maintenance).
    // Regular Users can submit & track Maintenance Requests, Complaints, and view Notices.
    // Accounts and Maintenance staff also get their role-assigned operational tabs.
    public class UserPortalForm : Form
    {
        private Panel sidebar;
        private Panel contentPanel;
        private Label lblPageTitle;
        private Button _activeButton;
        private readonly List<Button> _navButtons = new List<Button>();

        public UserPortalForm()
        {
            InitializeLayout();
            NavigateTo("My Requests & Complaints", () => new UserSelfServiceControl());
        }

        private void InitializeLayout()
        {
            Text = $"USER PANEL  —  Plaza Management System ({SessionManager.DisplayName} - {SessionManager.RoleName})";
            Size = new Size(1180, 720);
            MinimumSize = new Size(980, 620);
            StartPosition = FormStartPosition.CenterScreen;
            BackColor = Theme.PageBg;

            sidebar = new Panel
            {
                Dock = DockStyle.Left,
                Width = 235,
                BackColor = Color.FromArgb(15, 41, 66)
            };

            Panel brandBox = new Panel { Dock = DockStyle.Top, Height = 82, BackColor = Color.FromArgb(11, 30, 49) };
            brandBox.Controls.Add(new Label
            {
                Text = "USER PANEL",
                Font = new Font("Segoe UI", 14.5F, FontStyle.Bold),
                ForeColor = Color.White,
                Location = new Point(18, 18),
                AutoSize = true
            });
            brandBox.Controls.Add(new Label
            {
                Text = $"{SessionManager.RoleName} Portal",
                Font = Theme.FontSmall,
                ForeColor = Color.FromArgb(94, 234, 212),
                Location = new Point(19, 46),
                AutoSize = true
            });

            Panel userBox = new Panel { Dock = DockStyle.Bottom, Height = 104, BackColor = Color.FromArgb(11, 30, 49), Padding = new Padding(12) };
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

            FlowLayoutPanel navFlow = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                FlowDirection = FlowDirection.TopDown,
                WrapContents = false,
                AutoScroll = true,
                Padding = new Padding(8, 12, 8, 12),
                BackColor = Color.FromArgb(15, 41, 66)
            };

            AddNavButton(navFlow, "  My Requests & Complaints", "My Requests & Complaints", () => new UserSelfServiceControl(), true);
            AddNavButton(navFlow, "  Plaza Notices", "Active Plaza Notices", () => new UserNoticesViewControl(), true);
            AddNavButton(navFlow, "  Tenants & Leases", "Tenants & Leases", () => new TenantLeaseControl(), SessionManager.IsAccounts);
            AddNavButton(navFlow, "  Billing & Payments", "Billing & Payments", () => new BillingControl(), SessionManager.IsAccounts);
            AddNavButton(navFlow, "  Staff & Availability", "Staff & Availability", () => new StaffControl(), SessionManager.IsMaintenance);
            AddNavButton(navFlow, "  Assign Maintenance Jobs", "Maintenance & Repairs", () => new MaintenanceControl(), SessionManager.IsMaintenance);
            AddNavButton(navFlow, "  Reports & Analytics", "Reports & Analytics", () => new ReportsControl(), SessionManager.IsAccounts || SessionManager.IsMaintenance);

            sidebar.Controls.Add(navFlow);
            sidebar.Controls.Add(userBox);
            sidebar.Controls.Add(brandBox);

            Panel header = new Panel { Dock = DockStyle.Top, Height = 58, BackColor = Color.White, BorderStyle = BorderStyle.FixedSingle };
            lblPageTitle = new Label
            {
                Text = "My Requests & Complaints",
                Font = Theme.FontTitle,
                ForeColor = Theme.TextDark,
                Location = new Point(20, 14),
                AutoSize = true
            };
            header.Controls.Add(lblPageTitle);

            contentPanel = new Panel { Dock = DockStyle.Fill, BackColor = Theme.PageBg };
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
                BackColor = Color.FromArgb(15, 41, 66),
                ForeColor = Theme.SidebarText,
                Font = Theme.FontBodyBold,
                Cursor = Cursors.Hand,
                Margin = new Padding(0, 0, 0, 4)
            };
            btn.FlatAppearance.BorderSize = 0;
            btn.FlatAppearance.MouseOverBackColor = Theme.SidebarHover;
            btn.Click += (s, e) =>
            {
                foreach (Button b in _navButtons) b.BackColor = Color.FromArgb(15, 41, 66);
                btn.BackColor = Theme.SidebarActive;
                _activeButton = btn;
                NavigateTo(title, factory);
            };
            _navButtons.Add(btn);
            parent.Controls.Add(btn);
            if (_activeButton == null) { _activeButton = btn; btn.BackColor = Theme.SidebarActive; }
        }

        private void NavigateTo(string title, Func<UserControl> factory)
        {
            lblPageTitle.Text = title;
            contentPanel.SuspendLayout();
            foreach (Control old in contentPanel.Controls) old.Dispose();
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
                    if (!ValidationHelper.IsStrongPassword(txtNew.Text, out string msg)) { MessageBox.Show(msg); return; }
                    if (txtNew.Text != txtConf.Text) { MessageBox.Show("Passwords do not match."); return; }
                    new AuthRepository().UpdatePassword(SessionManager.CurrentUser.UserID, txtNew.Text);
                    MessageBox.Show("Password updated successfully!", "Saved", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    dlg.Close();
                };
                dlg.Controls.Add(btnSave);
                dlg.ShowDialog(this);
            }
        }
    }

    // Self-service control for regular users: Submit & Track Maintenance Requests and Complaints
    public class UserSelfServiceControl : UserControl
    {
        private readonly MaintenanceRepository _maintRepo = new MaintenanceRepository();
        private readonly ComplaintNoticeRepository _compRepo = new ComplaintNoticeRepository();
        private readonly PlazaRepository _plazaRepo = new PlazaRepository();

        private ComboBox cmbRShop, cmbRCategory, cmbRPriority, cmbCShop;
        private TextBox txtRDesc, txtCSubject, txtCDetails;
        private DataGridView gridMyRequests, gridMyComplaints;

        public UserSelfServiceControl()
        {
            InitializeLayout();
            LoadData();
        }

        private void InitializeLayout()
        {
            Dock = DockStyle.Fill;
            BackColor = Theme.PageBg;
            Padding = new Padding(14);

            TabControl tabs = new TabControl { Dock = DockStyle.Fill, Font = Theme.FontBodyBold };

            // Tab 1: Maintenance Requests
            TabPage tMaint = new TabPage("Submit & Track Maintenance Requests") { BackColor = Theme.PageBg, Padding = new Padding(10) };
            Panel rForm = Theme.CreateCardPanel();
            rForm.Dock = DockStyle.Top; rForm.Height = 122;
            rForm.Controls.Add(At(Theme.CreateLabel("Shop *", true), 14, 10));
            cmbRShop = Theme.CreateComboBox(240); cmbRShop.Location = new Point(14, 30); rForm.Controls.Add(cmbRShop);
            rForm.Controls.Add(At(Theme.CreateLabel("Category *", true), 268, 10));
            cmbRCategory = Theme.CreateComboBox(130);
            cmbRCategory.Items.AddRange(new object[] { "Plumbing", "Electrical", "Lifts", "Cleaning", "HVAC", "Security", "Other" });
            cmbRCategory.SelectedIndex = 0; cmbRCategory.Location = new Point(268, 30); rForm.Controls.Add(cmbRCategory);
            rForm.Controls.Add(At(Theme.CreateLabel("Priority", true), 412, 10));
            cmbRPriority = Theme.CreateComboBox(110);
            cmbRPriority.Items.AddRange(new object[] { "Low", "Medium", "High", "Urgent" });
            cmbRPriority.SelectedIndex = 1; cmbRPriority.Location = new Point(412, 30); rForm.Controls.Add(cmbRPriority);
            rForm.Controls.Add(At(Theme.CreateLabel("Description *", true), 14, 72));
            txtRDesc = Theme.CreateTextBox(480); txtRDesc.Location = new Point(110, 69); rForm.Controls.Add(txtRDesc);
            Button btnSubReq = Theme.CreateButton("Submit Request", Theme.Primary, 150, 34);
            btnSubReq.Location = new Point(604, 65);
            btnSubReq.Click += (s, e) =>
            {
                if (cmbRShop.SelectedValue == null || string.IsNullOrWhiteSpace(txtRDesc.Text))
                { MessageBox.Show("Select a shop and enter description."); return; }
                _maintRepo.CreateRequest(Convert.ToInt32(cmbRShop.SelectedValue), SessionManager.CurrentUser.PersonID, cmbRCategory.Text, cmbRPriority.Text, txtRDesc.Text);
                txtRDesc.Clear();
                LoadData();
                MessageBox.Show("Maintenance request submitted!", "Submitted", MessageBoxButtons.OK, MessageBoxIcon.Information);
            };
            rForm.Controls.Add(btnSubReq);

            gridMyRequests = new DataGridView { Dock = DockStyle.Fill };
            Theme.StyleDataGrid(gridMyRequests);
            gridMyRequests.CellFormatting += (s, e) => { if (e.Value != null) Theme.ColorStatusCell(e, e.Value.ToString()); };
            tMaint.Controls.Add(gridMyRequests);
            tMaint.Controls.Add(new Panel { Dock = DockStyle.Top, Height = 8 });
            tMaint.Controls.Add(rForm);

            // Tab 2: Complaints
            TabPage tComp = new TabPage("Submit & Track Complaints") { BackColor = Theme.PageBg, Padding = new Padding(10) };
            Panel cForm = Theme.CreateCardPanel();
            cForm.Dock = DockStyle.Top; cForm.Height = 122;
            cForm.Controls.Add(At(Theme.CreateLabel("Shop *", true), 14, 10));
            cmbCShop = Theme.CreateComboBox(240); cmbCShop.Location = new Point(14, 30); cForm.Controls.Add(cmbCShop);
            cForm.Controls.Add(At(Theme.CreateLabel("Subject *", true), 268, 10));
            txtCSubject = Theme.CreateTextBox(340); txtCSubject.Location = new Point(268, 30); cForm.Controls.Add(txtCSubject);
            cForm.Controls.Add(At(Theme.CreateLabel("Details *", true), 14, 72));
            txtCDetails = Theme.CreateTextBox(510); txtCDetails.Location = new Point(84, 69); cForm.Controls.Add(txtCDetails);
            Button btnSubComp = Theme.CreateButton("Submit Complaint", Theme.AccentBlue, 150, 34);
            btnSubComp.Location = new Point(608, 65);
            btnSubComp.Click += (s, e) =>
            {
                if (cmbCShop.SelectedValue == null || string.IsNullOrWhiteSpace(txtCSubject.Text) || string.IsNullOrWhiteSpace(txtCDetails.Text))
                { MessageBox.Show("Fill in shop, subject, and details."); return; }
                _compRepo.AddComplaint(SessionManager.CurrentUser.PersonID, Convert.ToInt32(cmbCShop.SelectedValue), txtCSubject.Text, txtCDetails.Text);
                txtCSubject.Clear(); txtCDetails.Clear();
                LoadData();
                MessageBox.Show("Complaint submitted!", "Submitted", MessageBoxButtons.OK, MessageBoxIcon.Information);
            };
            cForm.Controls.Add(btnSubComp);

            gridMyComplaints = new DataGridView { Dock = DockStyle.Fill };
            Theme.StyleDataGrid(gridMyComplaints);
            gridMyComplaints.CellFormatting += (s, e) => { if (e.Value != null) Theme.ColorStatusCell(e, e.Value.ToString()); };
            tComp.Controls.Add(gridMyComplaints);
            tComp.Controls.Add(new Panel { Dock = DockStyle.Top, Height = 8 });
            tComp.Controls.Add(cForm);

            tabs.TabPages.Add(tMaint);
            tabs.TabPages.Add(tComp);
            Controls.Add(tabs);
        }

        private void LoadData()
        {
            DataTable shops = _plazaRepo.GetShopDropdownList(vacantOnly: false);
            cmbRShop.DataSource = shops.Copy(); cmbRShop.DisplayMember = "DisplayText"; cmbRShop.ValueMember = "ShopID";
            cmbCShop.DataSource = shops.Copy(); cmbCShop.DisplayMember = "DisplayText"; cmbCShop.ValueMember = "ShopID";

            int pid = SessionManager.CurrentUser.PersonID;
            DataTable reqs = _maintRepo.GetRequests("All", "");
            if (!SessionManager.IsMaintenance && !SessionManager.IsAccounts)
            {
                DataView dv = reqs.DefaultView;
                dv.RowFilter = $"ReportedByPersonID = {pid}";
                gridMyRequests.DataSource = dv.ToTable();
            }
            else gridMyRequests.DataSource = reqs;
            Theme.HideColumns(gridMyRequests, "ShopID", "ReportedByPersonID");

            DataTable comps = _compRepo.GetComplaints("All");
            if (!SessionManager.IsMaintenance && !SessionManager.IsAccounts)
            {
                DataView dv = comps.DefaultView;
                dv.RowFilter = $"PersonID = {pid}";
                gridMyComplaints.DataSource = dv.ToTable();
            }
            else gridMyComplaints.DataSource = comps;
            Theme.HideColumns(gridMyComplaints, "PersonID", "ShopID");
        }

        private Label At(Label lbl, int x, int y) { lbl.Location = new Point(x, y); return lbl; }
    }

    public class UserNoticesViewControl : UserControl
    {
        public UserNoticesViewControl()
        {
            Dock = DockStyle.Fill;
            BackColor = Theme.PageBg;
            Padding = new Padding(14);
            DataGridView grid = new DataGridView { Dock = DockStyle.Fill };
            Theme.StyleDataGrid(grid);
            grid.DataSource = new ComplaintNoticeRepository().GetNotices(activeOnly: true);
            Theme.HideColumns(grid, "NoticeID", "IsActive");
            Controls.Add(grid);
        }
    }
}
