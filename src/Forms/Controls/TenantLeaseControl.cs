using System.Data;
using PlazaManagementSystem.Data;
using PlazaManagementSystem.Services;

namespace PlazaManagementSystem.Forms.Controls
{
    public class TenantLeaseControl : UserControl
    {
        private readonly PersonLeaseRepository _repo = new PersonLeaseRepository();
        private readonly PlazaRepository _plazaRepo = new PlazaRepository();

        // Tenants
        private DataGridView gridTenants;
        private TextBox txtTName, txtTPhone, txtTEmail, txtTCnic, txtTBiz, txtTAddr, txtTNotes, txtTSearch;
        private CheckBox chkTActive;
        private int _selectedTenantId = 0;

        // Owners
        private DataGridView gridOwners, gridOwnership;
        private TextBox txtOName, txtOPhone, txtOEmail, txtOCnic, txtOAddr, txtONotes;
        private ComboBox cmbOwnShop, cmbOwnOwner;
        private DateTimePicker dtpOwnStart;

        // Leases
        private DataGridView gridLeases;
        private ComboBox cmbLShop, cmbLTenant, cmbLFilter;
        private DateTimePicker dtpLStart, dtpLEnd;
        private TextBox txtLRent, txtLDeposit, txtLTerms;
        private int _selectedLeaseId = 0, _selectedLeaseShopId = 0;

        public TenantLeaseControl()
        {
            InitializeLayout();
            LoadAll();
        }

        private void InitializeLayout()
        {
            Dock = DockStyle.Fill;
            BackColor = Theme.PageBg;
            Padding = new Padding(14);

            TabControl tabs = new TabControl { Dock = DockStyle.Fill, Font = Theme.FontBodyBold };
            tabs.TabPages.Add(BuildLeasesTab());
            tabs.TabPages.Add(BuildTenantsTab());
            tabs.TabPages.Add(BuildOwnersTab());
            Controls.Add(tabs);
        }

        private TabPage BuildLeasesTab()
        {
            TabPage page = new TabPage("Leases") { BackColor = Theme.PageBg, Padding = new Padding(10) };
            Panel form = Theme.CreateCardPanel();
            form.Dock = DockStyle.Top;
            form.Height = 166;

            form.Controls.Add(At(Theme.CreateLabel("Shop (Vacant preferred) *", true), 14, 12));
            cmbLShop = Theme.CreateComboBox(260);
            cmbLShop.Location = new Point(14, 34);
            form.Controls.Add(cmbLShop);

            form.Controls.Add(At(Theme.CreateLabel("Tenant *", true), 290, 12));
            cmbLTenant = Theme.CreateComboBox(240);
            cmbLTenant.Location = new Point(290, 34);
            form.Controls.Add(cmbLTenant);

            form.Controls.Add(At(Theme.CreateLabel("Monthly Rent (Rs.) *", true), 546, 12));
            txtLRent = Theme.CreateTextBox(130);
            txtLRent.Location = new Point(546, 34);
            form.Controls.Add(txtLRent);

            form.Controls.Add(At(Theme.CreateLabel("Security Deposit", true), 692, 12));
            txtLDeposit = Theme.CreateTextBox(130);
            txtLDeposit.Text = "0";
            txtLDeposit.Location = new Point(692, 34);
            form.Controls.Add(txtLDeposit);

            form.Controls.Add(At(Theme.CreateLabel("Start Date", true), 14, 68));
            dtpLStart = new DateTimePicker { Location = new Point(14, 90), Width = 140, Format = DateTimePickerFormat.Short };
            form.Controls.Add(dtpLStart);

            form.Controls.Add(At(Theme.CreateLabel("End Date", true), 170, 68));
            dtpLEnd = new DateTimePicker { Location = new Point(170, 90), Width = 140, Format = DateTimePickerFormat.Short, Value = DateTime.Today.AddYears(1) };
            form.Controls.Add(dtpLEnd);

            form.Controls.Add(At(Theme.CreateLabel("Lease Terms", true), 326, 68));
            txtLTerms = Theme.CreateTextBox(496);
            txtLTerms.Location = new Point(326, 90);
            form.Controls.Add(txtLTerms);

            Button btnCreate = Theme.CreateButton("Create Active Lease", Theme.Primary, 160, 32);
            btnCreate.Location = new Point(14, 124);
            btnCreate.Click += BtnCreateLease_Click;

            Button btnTerminate = Theme.CreateButton("Terminate Selected", Theme.Danger, 150, 32);
            btnTerminate.Location = new Point(182, 124);
            btnTerminate.Click += (s, e) => ChangeLeaseStatus("Terminated");

            Button btnExpire = Theme.CreateButton("Mark Expired", Theme.Warning, 120, 32);
            btnExpire.Location = new Point(340, 124);
            btnExpire.Click += (s, e) => ChangeLeaseStatus("Expired");

            form.Controls.Add(At(Theme.CreateLabel("Filter Status:", true), 560, 130));
            cmbLFilter = Theme.CreateComboBox(130);
            cmbLFilter.Items.AddRange(new object[] { "All", "Active", "Expired", "Terminated" });
            cmbLFilter.SelectedIndex = 0;
            cmbLFilter.Location = new Point(660, 126);
            cmbLFilter.SelectedIndexChanged += (s, e) => LoadLeases();

            form.Controls.Add(btnCreate);
            form.Controls.Add(btnTerminate);
            form.Controls.Add(btnExpire);
            form.Controls.Add(cmbLFilter);

            gridLeases = new DataGridView { Dock = DockStyle.Fill };
            Theme.StyleDataGrid(gridLeases);
            gridLeases.CellFormatting += (s, e) => { if (e.Value != null) Theme.ColorStatusCell(e, e.Value.ToString()); };
            gridLeases.SelectionChanged += (s, e) =>
            {
                if (gridLeases.CurrentRow == null) return;
                _selectedLeaseId = Convert.ToInt32(gridLeases.CurrentRow.Cells["LeaseID"].Value);
                _selectedLeaseShopId = Convert.ToInt32(gridLeases.CurrentRow.Cells["ShopID"].Value);
            };

            page.Controls.Add(gridLeases);
            page.Controls.Add(new Panel { Dock = DockStyle.Top, Height = 10 });
            page.Controls.Add(form);
            return page;
        }

        private TabPage BuildTenantsTab()
        {
            TabPage page = new TabPage("Tenants") { BackColor = Theme.PageBg, Padding = new Padding(10) };
            Panel form = Theme.CreateCardPanel();
            form.Dock = DockStyle.Top;
            form.Height = 166;

            form.Controls.Add(At(Theme.CreateLabel("Full Name *", true), 14, 12));
            txtTName = Theme.CreateTextBox(180); txtTName.Location = new Point(14, 34); form.Controls.Add(txtTName);

            form.Controls.Add(At(Theme.CreateLabel("Phone *", true), 208, 12));
            txtTPhone = Theme.CreateTextBox(130); txtTPhone.Location = new Point(208, 34); form.Controls.Add(txtTPhone);

            form.Controls.Add(At(Theme.CreateLabel("Email", true), 352, 12));
            txtTEmail = Theme.CreateTextBox(180); txtTEmail.Location = new Point(352, 34); form.Controls.Add(txtTEmail);

            form.Controls.Add(At(Theme.CreateLabel("CNIC", true), 546, 12));
            txtTCnic = Theme.CreateTextBox(140); txtTCnic.Location = new Point(546, 34); form.Controls.Add(txtTCnic);

            form.Controls.Add(At(Theme.CreateLabel("Business Name", true), 700, 12));
            txtTBiz = Theme.CreateTextBox(170); txtTBiz.Location = new Point(700, 34); form.Controls.Add(txtTBiz);

            form.Controls.Add(At(Theme.CreateLabel("Address", true), 14, 68));
            txtTAddr = Theme.CreateTextBox(324); txtTAddr.Location = new Point(14, 90); form.Controls.Add(txtTAddr);

            form.Controls.Add(At(Theme.CreateLabel("Notes", true), 352, 68));
            txtTNotes = Theme.CreateTextBox(334); txtTNotes.Location = new Point(352, 90); form.Controls.Add(txtTNotes);

            chkTActive = new CheckBox { Text = "Active", Checked = true, Location = new Point(700, 92), AutoSize = true };
            form.Controls.Add(chkTActive);

            Button btnAdd = Theme.CreateButton("Add Tenant", Theme.Primary, 115, 32);
            btnAdd.Location = new Point(14, 124);
            btnAdd.Click += BtnAddTenant_Click;

            Button btnUpdate = Theme.CreateButton("Update Tenant", Theme.AccentBlue, 125, 32);
            btnUpdate.Location = new Point(136, 124);
            btnUpdate.Click += BtnUpdateTenant_Click;

            Button btnClear = Theme.CreateButton("Clear", Theme.Muted, 80, 32);
            btnClear.Location = new Point(268, 124);
            btnClear.Click += (s, e) => ClearTenantForm();

            form.Controls.Add(At(Theme.CreateLabel("Search:", true), 460, 130));
            txtTSearch = Theme.CreateTextBox(200); txtTSearch.Location = new Point(520, 128);
            txtTSearch.TextChanged += (s, e) => gridTenants.DataSource = _repo.GetTenants(txtTSearch.Text);

            form.Controls.Add(btnAdd); form.Controls.Add(btnUpdate); form.Controls.Add(btnClear); form.Controls.Add(txtTSearch);

            gridTenants = new DataGridView { Dock = DockStyle.Fill };
            Theme.StyleDataGrid(gridTenants);
            gridTenants.SelectionChanged += GridTenants_SelectionChanged;

            page.Controls.Add(gridTenants);
            page.Controls.Add(new Panel { Dock = DockStyle.Top, Height = 10 });
            page.Controls.Add(form);
            return page;
        }

        private TabPage BuildOwnersTab()
        {
            TabPage page = new TabPage("Shop Owners & History") { BackColor = Theme.PageBg, Padding = new Padding(10) };

            Panel form = Theme.CreateCardPanel();
            form.Dock = DockStyle.Top;
            form.Height = 152;

            form.Controls.Add(At(Theme.CreateLabel("Owner Name *", true), 14, 10));
            txtOName = Theme.CreateTextBox(170); txtOName.Location = new Point(14, 30); form.Controls.Add(txtOName);
            form.Controls.Add(At(Theme.CreateLabel("Phone *", true), 196, 10));
            txtOPhone = Theme.CreateTextBox(120); txtOPhone.Location = new Point(196, 30); form.Controls.Add(txtOPhone);
            form.Controls.Add(At(Theme.CreateLabel("Email", true), 328, 10));
            txtOEmail = Theme.CreateTextBox(170); txtOEmail.Location = new Point(328, 30); form.Controls.Add(txtOEmail);
            form.Controls.Add(At(Theme.CreateLabel("CNIC", true), 510, 10));
            txtOCnic = Theme.CreateTextBox(130); txtOCnic.Location = new Point(510, 30); form.Controls.Add(txtOCnic);
            form.Controls.Add(At(Theme.CreateLabel("Notes", true), 652, 10));
            txtONotes = Theme.CreateTextBox(190); txtONotes.Location = new Point(652, 30); form.Controls.Add(txtONotes);

            txtOAddr = Theme.CreateTextBox(250); txtOAddr.Location = new Point(14, 66); txtOAddr.PlaceholderText = "Address (optional)"; form.Controls.Add(txtOAddr);

            Button btnAddOwner = Theme.CreateButton("Add Shop Owner", Theme.Primary, 138, 30);
            btnAddOwner.Location = new Point(278, 63);
            btnAddOwner.Click += BtnAddOwner_Click;
            form.Controls.Add(btnAddOwner);

            // Assign shop ownership row
            form.Controls.Add(At(Theme.CreateLabel("Link Shop:", true), 14, 110));
            cmbOwnShop = Theme.CreateComboBox(210); cmbOwnShop.Location = new Point(88, 107); form.Controls.Add(cmbOwnShop);
            form.Controls.Add(At(Theme.CreateLabel("Owner:", true), 312, 110));
            cmbOwnOwner = Theme.CreateComboBox(180); cmbOwnOwner.Location = new Point(366, 107); form.Controls.Add(cmbOwnOwner);
            dtpOwnStart = new DateTimePicker { Location = new Point(560, 107), Width = 120, Format = DateTimePickerFormat.Short }; form.Controls.Add(dtpOwnStart);

            Button btnLink = Theme.CreateButton("Add Ownership", Theme.AccentBlue, 130, 30);
            btnLink.Location = new Point(692, 105);
            btnLink.Click += BtnAddOwnership_Click;
            form.Controls.Add(btnLink);

            SplitContainer split = new SplitContainer { Dock = DockStyle.Fill, Orientation = Orientation.Horizontal, SplitterDistance = 175 };
            gridOwners = new DataGridView { Dock = DockStyle.Fill };
            Theme.StyleDataGrid(gridOwners);
            gridOwnership = new DataGridView { Dock = DockStyle.Fill };
            Theme.StyleDataGrid(gridOwnership);

            split.Panel1.Controls.Add(gridOwners);
            split.Panel1.Controls.Add(new Label { Text = "Registered Shop Owners", Font = Theme.FontBodyBold, Dock = DockStyle.Top, Height = 22 });
            split.Panel2.Controls.Add(gridOwnership);
            split.Panel2.Controls.Add(new Label { Text = "Shop Ownership History", Font = Theme.FontBodyBold, Dock = DockStyle.Top, Height = 22 });

            page.Controls.Add(split);
            page.Controls.Add(new Panel { Dock = DockStyle.Top, Height = 10 });
            page.Controls.Add(form);
            return page;
        }

        private void LoadAll()
        {
            DataTable tenants = _repo.GetTenants();
            gridTenants.DataSource = tenants;

            cmbLTenant.DataSource = _repo.GetTenantDropdown();
            cmbLTenant.DisplayMember = "DisplayText";
            cmbLTenant.ValueMember = "TenantID";

            DataTable allShops = _plazaRepo.GetShopDropdownList(vacantOnly: false);
            cmbLShop.DataSource = allShops.Copy();
            cmbLShop.DisplayMember = "DisplayText";
            cmbLShop.ValueMember = "ShopID";

            cmbOwnShop.DataSource = allShops.Copy();
            cmbOwnShop.DisplayMember = "DisplayText";
            cmbOwnShop.ValueMember = "ShopID";

            DataTable owners = _repo.GetOwners();
            gridOwners.DataSource = owners;
            cmbOwnOwner.DataSource = owners.Copy();
            cmbOwnOwner.DisplayMember = "FullName";
            cmbOwnOwner.ValueMember = "OwnerID";

            gridOwnership.DataSource = _repo.GetOwnershipHistory();
            LoadLeases();
        }

        private void LoadLeases()
        {
            gridLeases.DataSource = _repo.GetLeases(cmbLFilter.SelectedItem?.ToString() ?? "All");
            Theme.HideColumns(gridLeases, "ShopID", "TenantID");
        }

        private void BtnAddTenant_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtTName.Text) || !ValidationHelper.IsValidPhone(txtTPhone.Text))
            { MessageBox.Show("Enter valid tenant name and phone number.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
            if (!ValidationHelper.IsValidEmail(txtTEmail.Text))
            { MessageBox.Show("Enter a valid email address.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }

            try
            {
                _repo.AddTenant(txtTName.Text, txtTPhone.Text, txtTEmail.Text, txtTCnic.Text, txtTAddr.Text, txtTBiz.Text, txtTNotes.Text);
                LoadAll();
                ClearTenantForm();
                MessageBox.Show("Tenant added successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex) { ShowErr(ex); }
        }

        private void BtnUpdateTenant_Click(object sender, EventArgs e)
        {
            if (_selectedTenantId == 0) { MessageBox.Show("Select a tenant first."); return; }
            try
            {
                _repo.UpdateTenant(_selectedTenantId, txtTName.Text, txtTPhone.Text, txtTEmail.Text, txtTCnic.Text, txtTAddr.Text, txtTBiz.Text, txtTNotes.Text, chkTActive.Checked);
                LoadAll();
                MessageBox.Show("Tenant updated.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex) { ShowErr(ex); }
        }

        private void BtnAddOwner_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtOName.Text) || !ValidationHelper.IsValidPhone(txtOPhone.Text))
            { MessageBox.Show("Enter owner name and phone.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
            try
            {
                _repo.AddOwner(txtOName.Text, txtOPhone.Text, txtOEmail.Text, txtOCnic.Text, txtOAddr.Text, txtONotes.Text);
                LoadAll();
                txtOName.Clear(); txtOPhone.Clear(); txtOEmail.Clear(); txtOCnic.Clear(); txtOAddr.Clear(); txtONotes.Clear();
                MessageBox.Show("Shop owner registered.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex) { ShowErr(ex); }
        }

        private void BtnAddOwnership_Click(object sender, EventArgs e)
        {
            if (cmbOwnShop.SelectedValue == null || cmbOwnOwner.SelectedValue == null) return;
            try
            {
                _repo.AddOwnership(Convert.ToInt32(cmbOwnShop.SelectedValue), Convert.ToInt32(cmbOwnOwner.SelectedValue), dtpOwnStart.Value, null);
                gridOwnership.DataSource = _repo.GetOwnershipHistory();
                MessageBox.Show("Ownership record added.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex) { ShowErr(ex); }
        }

        private void BtnCreateLease_Click(object sender, EventArgs e)
        {
            if (cmbLShop.SelectedValue == null || cmbLTenant.SelectedValue == null)
            { MessageBox.Show("Select a shop and tenant."); return; }
            if (!ValidationHelper.IsPositiveDecimal(txtLRent.Text, out decimal rent))
            { MessageBox.Show("Enter a valid positive monthly rent."); return; }
            if (!ValidationHelper.IsNonNegativeDecimal(txtLDeposit.Text, out decimal deposit))
            { MessageBox.Show("Enter a valid security deposit."); return; }
            if (dtpLEnd.Value.Date < dtpLStart.Value.Date)
            { MessageBox.Show("End date must be on or after start date."); return; }

            try
            {
                _repo.CreateLease(Convert.ToInt32(cmbLShop.SelectedValue), Convert.ToInt32(cmbLTenant.SelectedValue),
                    dtpLStart.Value, dtpLEnd.Value, rent, deposit, txtLTerms.Text);
                LoadAll();
                txtLRent.Clear(); txtLTerms.Clear();
                MessageBox.Show("Active lease created and shop marked as Occupied!", "Lease Created", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex) { ShowErr(ex); }
        }

        private void ChangeLeaseStatus(string status)
        {
            if (_selectedLeaseId == 0) { MessageBox.Show("Select a lease first."); return; }
            if (MessageBox.Show($"Mark selected lease as '{status}'? The shop will become Vacant if no other active lease exists.",
                "Confirm Status Change", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
            try
            {
                _repo.UpdateLeaseStatus(_selectedLeaseId, _selectedLeaseShopId, status);
                LoadAll();
                MessageBox.Show($"Lease marked as {status}.", "Updated", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex) { ShowErr(ex); }
        }

        private void GridTenants_SelectionChanged(object sender, EventArgs e)
        {
            if (gridTenants.CurrentRow == null) return;
            _selectedTenantId = Convert.ToInt32(gridTenants.CurrentRow.Cells["TenantID"].Value);
            txtTName.Text = gridTenants.CurrentRow.Cells["FullName"].Value?.ToString();
            txtTPhone.Text = gridTenants.CurrentRow.Cells["Phone"].Value?.ToString();
            txtTEmail.Text = gridTenants.CurrentRow.Cells["Email"].Value?.ToString();
            txtTCnic.Text = gridTenants.CurrentRow.Cells["CNIC"].Value?.ToString();
            txtTBiz.Text = gridTenants.CurrentRow.Cells["BusinessName"].Value?.ToString();
            txtTAddr.Text = gridTenants.CurrentRow.Cells["Address"].Value?.ToString();
            txtTNotes.Text = gridTenants.CurrentRow.Cells["Notes"].Value?.ToString();
            chkTActive.Checked = Convert.ToBoolean(gridTenants.CurrentRow.Cells["IsActive"].Value);
        }

        private void ClearTenantForm()
        {
            _selectedTenantId = 0;
            txtTName.Clear(); txtTPhone.Clear(); txtTEmail.Clear(); txtTCnic.Clear(); txtTBiz.Clear(); txtTAddr.Clear(); txtTNotes.Clear();
            chkTActive.Checked = true;
        }

        private Label At(Label lbl, int x, int y) { lbl.Location = new Point(x, y); return lbl; }
        private void ShowErr(Exception ex) => MessageBox.Show(ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
    }
}
