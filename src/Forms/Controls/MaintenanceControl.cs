using PlazaManagementSystem.Data;

namespace PlazaManagementSystem.Forms.Controls
{
    public class MaintenanceControl : UserControl
    {
        private readonly MaintenanceRepository _repo = new MaintenanceRepository();
        private readonly PlazaRepository _plazaRepo = new PlazaRepository();
        private readonly PersonLeaseRepository _personRepo = new PersonLeaseRepository();
        private readonly StaffRepository _staffRepo = new StaffRepository();

        // Requests tab
        private DataGridView gridRequests;
        private ComboBox cmbShop, cmbReporter, cmbCategory, cmbPriority, cmbStatusFilter;
        private TextBox txtDesc, txtSearch;
        private ComboBox cmbAvailStaff;
        private TextBox txtAssignNotes;
        private Label lblSelectedReq;
        private int _selectedReqId = 0;

        // Work Assignments tab
        private DataGridView gridAssignments;
        private ComboBox cmbWorkStatus;
        private TextBox txtWorkNotes;
        private int _selectedAssignId = 0, _selectedAssignReqId = 0;

        public MaintenanceControl()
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
            tabs.TabPages.Add(BuildRequestsTab());
            tabs.TabPages.Add(BuildAssignmentsTab());
            Controls.Add(tabs);
        }

        private TabPage BuildRequestsTab()
        {
            TabPage page = new TabPage("Maintenance Requests") { BackColor = Theme.PageBg, Padding = new Padding(10) };

            Panel createCard = Theme.CreateCardPanel();
            createCard.Dock = DockStyle.Top;
            createCard.Height = 128;

            createCard.Controls.Add(At(Theme.CreateLabel("Shop *", true), 14, 10));
            cmbShop = Theme.CreateComboBox(220); cmbShop.Location = new Point(14, 30); createCard.Controls.Add(cmbShop);

            createCard.Controls.Add(At(Theme.CreateLabel("Reported By *", true), 246, 10));
            cmbReporter = Theme.CreateComboBox(210); cmbReporter.Location = new Point(246, 30); createCard.Controls.Add(cmbReporter);

            createCard.Controls.Add(At(Theme.CreateLabel("Category *", true), 468, 10));
            cmbCategory = Theme.CreateComboBox(130);
            cmbCategory.Items.AddRange(new object[] { "Plumbing", "Electrical", "Lifts", "Cleaning", "HVAC", "Security", "Other" });
            cmbCategory.SelectedIndex = 0;
            cmbCategory.Location = new Point(468, 30); createCard.Controls.Add(cmbCategory);

            createCard.Controls.Add(At(Theme.CreateLabel("Priority *", true), 610, 10));
            cmbPriority = Theme.CreateComboBox(110);
            cmbPriority.Items.AddRange(new object[] { "Low", "Medium", "High", "Urgent" });
            cmbPriority.SelectedIndex = 1;
            cmbPriority.Location = new Point(610, 30); createCard.Controls.Add(cmbPriority);

            createCard.Controls.Add(At(Theme.CreateLabel("Issue Description:", true), 14, 74));
            txtDesc = Theme.CreateTextBox(360); txtDesc.Location = new Point(132, 71); createCard.Controls.Add(txtDesc);

            Button btnCreate = Theme.CreateButton("Submit Request", Theme.Primary, 130, 32);
            btnCreate.Location = new Point(504, 68);
            btnCreate.Click += BtnCreate_Click;
            createCard.Controls.Add(btnCreate);

            txtSearch = Theme.CreateTextBox(120); txtSearch.Location = new Point(650, 71); txtSearch.PlaceholderText = "Search...";
            txtSearch.TextChanged += (s, e) => LoadRequests();
            createCard.Controls.Add(txtSearch);

            cmbStatusFilter = Theme.CreateComboBox(110);
            cmbStatusFilter.Items.AddRange(new object[] { "All", "Open", "Assigned", "In Progress", "Completed", "Cancelled" });
            cmbStatusFilter.SelectedIndex = 0;
            cmbStatusFilter.Location = new Point(780, 70);
            cmbStatusFilter.SelectedIndexChanged += (s, e) => LoadRequests();
            createCard.Controls.Add(cmbStatusFilter);

            // Bottom panel: Assign available staff
            Panel assignCard = Theme.CreateCardPanel();
            assignCard.Dock = DockStyle.Bottom;
            assignCard.Height = 96;
            assignCard.BackColor = Color.FromArgb(239, 246, 255);

            lblSelectedReq = Theme.CreateLabel("Select a maintenance request above to assign available staff.", true, Theme.AccentBlue);
            lblSelectedReq.Location = new Point(14, 10);
            assignCard.Controls.Add(lblSelectedReq);

            assignCard.Controls.Add(At(Theme.CreateLabel("Available Staff Today:", true), 14, 42));
            cmbAvailStaff = Theme.CreateComboBox(260); cmbAvailStaff.Location = new Point(160, 39); assignCard.Controls.Add(cmbAvailStaff);

            assignCard.Controls.Add(At(Theme.CreateLabel("Instructions:", true), 434, 42));
            txtAssignNotes = Theme.CreateTextBox(200); txtAssignNotes.Location = new Point(518, 39); assignCard.Controls.Add(txtAssignNotes);

            Button btnAssign = Theme.CreateButton("Assign Staff", Theme.AccentBlue, 120, 34);
            btnAssign.Location = new Point(730, 35);
            btnAssign.Click += BtnAssign_Click;
            assignCard.Controls.Add(btnAssign);

            gridRequests = new DataGridView { Dock = DockStyle.Fill };
            Theme.StyleDataGrid(gridRequests);
            gridRequests.CellFormatting += (s, e) => { if (e.Value != null) Theme.ColorStatusCell(e, e.Value.ToString()); };
            gridRequests.SelectionChanged += (s, e) =>
            {
                if (gridRequests.CurrentRow == null) return;
                _selectedReqId = Convert.ToInt32(gridRequests.CurrentRow.Cells["RequestID"].Value);
                string shop = gridRequests.CurrentRow.Cells["ShopNumber"].Value?.ToString();
                string cat = gridRequests.CurrentRow.Cells["Category"].Value?.ToString();
                string status = gridRequests.CurrentRow.Cells["RequestStatus"].Value?.ToString();
                lblSelectedReq.Text = $"Selected Request #{_selectedReqId}: {shop} - {cat} (Status: {status})";
            };

            page.Controls.Add(gridRequests);
            page.Controls.Add(new Panel { Dock = DockStyle.Top, Height = 8 });
            page.Controls.Add(createCard);
            page.Controls.Add(new Panel { Dock = DockStyle.Bottom, Height = 8 });
            page.Controls.Add(assignCard);
            return page;
        }

        private TabPage BuildAssignmentsTab()
        {
            TabPage page = new TabPage("Work Assignments & History") { BackColor = Theme.PageBg, Padding = new Padding(10) };

            Panel updCard = Theme.CreateCardPanel();
            updCard.Dock = DockStyle.Top;
            updCard.Height = 90;

            updCard.Controls.Add(At(Theme.CreateLabel("Update Selected Assignment Status:", true), 14, 14));
            cmbWorkStatus = Theme.CreateComboBox(150);
            cmbWorkStatus.Items.AddRange(new object[] { "Assigned", "In Progress", "Completed" });
            cmbWorkStatus.SelectedIndex = 1;
            cmbWorkStatus.Location = new Point(14, 38); updCard.Controls.Add(cmbWorkStatus);

            updCard.Controls.Add(At(Theme.CreateLabel("Work / Completion Notes:", true), 180, 14));
            txtWorkNotes = Theme.CreateTextBox(430); txtWorkNotes.Location = new Point(180, 38); updCard.Controls.Add(txtWorkNotes);

            Button btnUpd = Theme.CreateButton("Save Progress", Theme.Success, 140, 34);
            btnUpd.Location = new Point(628, 34);
            btnUpd.Click += BtnUpdateWork_Click;
            updCard.Controls.Add(btnUpd);

            gridAssignments = new DataGridView { Dock = DockStyle.Fill };
            Theme.StyleDataGrid(gridAssignments);
            gridAssignments.CellFormatting += (s, e) => { if (e.Value != null) Theme.ColorStatusCell(e, e.Value.ToString()); };
            gridAssignments.SelectionChanged += (s, e) =>
            {
                if (gridAssignments.CurrentRow == null) return;
                _selectedAssignId = Convert.ToInt32(gridAssignments.CurrentRow.Cells["AssignmentID"].Value);
                _selectedAssignReqId = Convert.ToInt32(gridAssignments.CurrentRow.Cells["RequestID"].Value);
                txtWorkNotes.Text = gridAssignments.CurrentRow.Cells["WorkNotes"].Value?.ToString() ?? "";
                string cur = gridAssignments.CurrentRow.Cells["AssignmentStatus"].Value?.ToString();
                if (cur == "Assigned" || cur == "In Progress" || cur == "Completed")
                    cmbWorkStatus.Text = cur;
            };

            page.Controls.Add(gridAssignments);
            page.Controls.Add(new Panel { Dock = DockStyle.Top, Height = 8 });
            page.Controls.Add(updCard);
            return page;
        }

        private void LoadAll()
        {
            cmbShop.DataSource = _plazaRepo.GetShopDropdownList(vacantOnly: false);
            cmbShop.DisplayMember = "DisplayText";
            cmbShop.ValueMember = "ShopID";

            cmbReporter.DataSource = _personRepo.GetAllPersonsDropdown();
            cmbReporter.DisplayMember = "DisplayText";
            cmbReporter.ValueMember = "PersonID";

            cmbAvailStaff.DataSource = _staffRepo.GetAvailableStaff(DateTime.Today);
            cmbAvailStaff.DisplayMember = "DisplayText";
            cmbAvailStaff.ValueMember = "StaffID";

            LoadRequests();
            LoadAssignments();
        }

        private void LoadRequests()
        {
            gridRequests.DataSource = _repo.GetRequests(cmbStatusFilter.SelectedItem?.ToString() ?? "All", txtSearch.Text);
            Theme.HideColumns(gridRequests, "ShopID", "ReportedByPersonID");
        }

        private void LoadAssignments()
        {
            gridAssignments.DataSource = _repo.GetWorkAssignments();
        }

        private void BtnCreate_Click(object sender, EventArgs e)
        {
            if (cmbShop.SelectedValue == null || cmbReporter.SelectedValue == null || string.IsNullOrWhiteSpace(txtDesc.Text))
            {
                MessageBox.Show("Select shop, reporter, and enter issue description.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            try
            {
                _repo.CreateRequest(Convert.ToInt32(cmbShop.SelectedValue), Convert.ToInt32(cmbReporter.SelectedValue),
                    cmbCategory.Text, cmbPriority.Text, txtDesc.Text);
                txtDesc.Clear();
                LoadRequests();
                MessageBox.Show("Maintenance request submitted!", "Submitted", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex) { MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }

        private void BtnAssign_Click(object sender, EventArgs e)
        {
            if (_selectedReqId == 0) { MessageBox.Show("Select a maintenance request first."); return; }
            if (cmbAvailStaff.SelectedValue == null)
            { MessageBox.Show("No staff marked 'Available' for today. Update Staff Availability first."); return; }
            try
            {
                _repo.AssignStaff(_selectedReqId, Convert.ToInt32(cmbAvailStaff.SelectedValue), txtAssignNotes.Text);
                txtAssignNotes.Clear();
                LoadRequests();
                LoadAssignments();
                MessageBox.Show("Available staff assigned successfully! Assignment history preserved.", "Assigned", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex) { MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }

        private void BtnUpdateWork_Click(object sender, EventArgs e)
        {
            if (_selectedAssignId == 0) { MessageBox.Show("Select a work assignment row first."); return; }
            try
            {
                _repo.UpdateAssignmentProgress(_selectedAssignId, _selectedAssignReqId, cmbWorkStatus.Text, txtWorkNotes.Text);
                LoadRequests();
                LoadAssignments();
                MessageBox.Show("Repair progress updated!", "Updated", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex) { MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }

        private Label At(Label lbl, int x, int y) { lbl.Location = new Point(x, y); return lbl; }
    }
}
