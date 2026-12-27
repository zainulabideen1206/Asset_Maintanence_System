using PlazaManagementSystem.Data;
using PlazaManagementSystem.Services;

namespace PlazaManagementSystem.Forms.Controls
{
    public class ComplaintNoticeControl : UserControl
    {
        private readonly ComplaintNoticeRepository _repo = new ComplaintNoticeRepository();
        private readonly PlazaRepository _plazaRepo = new PlazaRepository();
        private readonly PersonLeaseRepository _personRepo = new PersonLeaseRepository();

        // Complaints
        private DataGridView gridComplaints;
        private ComboBox cmbCShop, cmbCPerson, cmbCStatus, cmbCFilter;
        private TextBox txtCSubject, txtCDetails, txtCResolution;
        private int _selectedComplaintId = 0;

        // Notices
        private DataGridView gridNotices;
        private TextBox txtNTitle, txtNText;
        private ComboBox cmbNType;
        private DateTimePicker dtpNIssue, dtpNExpiry;
        private int _selectedNoticeId = 0;

        public ComplaintNoticeControl()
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
            tabs.TabPages.Add(BuildComplaintsTab());
            tabs.TabPages.Add(BuildNoticesTab());
            Controls.Add(tabs);
        }

        private TabPage BuildComplaintsTab()
        {
            TabPage page = new TabPage("Tenant Complaints") { BackColor = Theme.PageBg, Padding = new Padding(10) };

            Panel form = Theme.CreateCardPanel();
            form.Dock = DockStyle.Top;
            form.Height = 148;

            form.Controls.Add(At(Theme.CreateLabel("Submitted By *", true), 14, 10));
            cmbCPerson = Theme.CreateComboBox(200); cmbCPerson.Location = new Point(14, 30); form.Controls.Add(cmbCPerson);

            form.Controls.Add(At(Theme.CreateLabel("Shop *", true), 226, 10));
            cmbCShop = Theme.CreateComboBox(210); cmbCShop.Location = new Point(226, 30); form.Controls.Add(cmbCShop);

            form.Controls.Add(At(Theme.CreateLabel("Subject *", true), 448, 10));
            txtCSubject = Theme.CreateTextBox(260); txtCSubject.Location = new Point(448, 30); form.Controls.Add(txtCSubject);

            form.Controls.Add(At(Theme.CreateLabel("Filter:", true), 724, 10));
            cmbCFilter = Theme.CreateComboBox(120);
            cmbCFilter.Items.AddRange(new object[] { "All", "Open", "Under Review", "Resolved" });
            cmbCFilter.SelectedIndex = 0;
            cmbCFilter.Location = new Point(724, 30);
            cmbCFilter.SelectedIndexChanged += (s, e) => LoadComplaints();
            form.Controls.Add(cmbCFilter);

            form.Controls.Add(At(Theme.CreateLabel("Complaint Details *", true), 14, 66));
            txtCDetails = Theme.CreateTextBox(694); txtCDetails.Location = new Point(14, 86); form.Controls.Add(txtCDetails);

            Button btnAdd = Theme.CreateButton("Register Complaint", Theme.Primary, 150, 32);
            btnAdd.Location = new Point(720, 82);
            btnAdd.Click += BtnAddComplaint_Click;
            form.Controls.Add(btnAdd);

            // Bottom: Update selected complaint status
            Panel upd = Theme.CreateCardPanel();
            upd.Dock = DockStyle.Bottom;
            upd.Height = 76;
            upd.Controls.Add(At(Theme.CreateLabel("Update Status:", true), 14, 26));
            cmbCStatus = Theme.CreateComboBox(135);
            cmbCStatus.Items.AddRange(new object[] { "Open", "Under Review", "Resolved" });
            cmbCStatus.SelectedIndex = 1;
            cmbCStatus.Location = new Point(116, 22); upd.Controls.Add(cmbCStatus);

            upd.Controls.Add(At(Theme.CreateLabel("Resolution Notes:", true), 266, 26));
            txtCResolution = Theme.CreateTextBox(410); txtCResolution.Location = new Point(386, 22); upd.Controls.Add(txtCResolution);

            Button btnUpd = Theme.CreateButton("Save Status", Theme.AccentBlue, 115, 32);
            btnUpd.Location = new Point(808, 19);
            btnUpd.Click += BtnUpdateComplaint_Click;
            upd.Controls.Add(btnUpd);

            if (!SessionManager.CanManageComplaints)
                upd.Enabled = false;

            gridComplaints = new DataGridView { Dock = DockStyle.Fill };
            Theme.StyleDataGrid(gridComplaints);
            gridComplaints.CellFormatting += (s, e) => { if (e.Value != null) Theme.ColorStatusCell(e, e.Value.ToString()); };
            gridComplaints.SelectionChanged += (s, e) =>
            {
                if (gridComplaints.CurrentRow == null) return;
                _selectedComplaintId = Convert.ToInt32(gridComplaints.CurrentRow.Cells["ComplaintID"].Value);
                cmbCStatus.Text = gridComplaints.CurrentRow.Cells["Status"].Value?.ToString();
                txtCResolution.Text = gridComplaints.CurrentRow.Cells["ResolutionNotes"].Value?.ToString() ?? "";
            };

            page.Controls.Add(gridComplaints);
            page.Controls.Add(new Panel { Dock = DockStyle.Top, Height = 8 });
            page.Controls.Add(form);
            page.Controls.Add(new Panel { Dock = DockStyle.Bottom, Height = 8 });
            page.Controls.Add(upd);
            return page;
        }

        private TabPage BuildNoticesTab()
        {
            TabPage page = new TabPage("Plaza Notices") { BackColor = Theme.PageBg, Padding = new Padding(10) };

            Panel form = Theme.CreateCardPanel();
            form.Dock = DockStyle.Top;
            form.Height = 148;

            form.Controls.Add(At(Theme.CreateLabel("Notice Title *", true), 14, 10));
            txtNTitle = Theme.CreateTextBox(260); txtNTitle.Location = new Point(14, 30); form.Controls.Add(txtNTitle);

            form.Controls.Add(At(Theme.CreateLabel("Type", true), 288, 10));
            cmbNType = Theme.CreateComboBox(130);
            cmbNType.Items.AddRange(new object[] { "General", "Maintenance", "Safety", "Water", "Electricity" });
            cmbNType.SelectedIndex = 0;
            cmbNType.Location = new Point(288, 30); form.Controls.Add(cmbNType);

            form.Controls.Add(At(Theme.CreateLabel("Issue Date", true), 432, 10));
            dtpNIssue = new DateTimePicker { Location = new Point(432, 30), Width = 120, Format = DateTimePickerFormat.Short }; form.Controls.Add(dtpNIssue);

            form.Controls.Add(At(Theme.CreateLabel("Expiry Date", true), 566, 10));
            dtpNExpiry = new DateTimePicker { Location = new Point(566, 30), Width = 120, Format = DateTimePickerFormat.Short, Value = DateTime.Today.AddDays(10) }; form.Controls.Add(dtpNExpiry);

            form.Controls.Add(At(Theme.CreateLabel("Notice Message *", true), 14, 66));
            txtNText = Theme.CreateTextBox(540); txtNText.Location = new Point(14, 86); form.Controls.Add(txtNText);

            Button btnPub = Theme.CreateButton("Publish Notice", Theme.Primary, 135, 34);
            btnPub.Location = new Point(566, 82);
            btnPub.Click += BtnPublishNotice_Click;

            Button btnDeact = Theme.CreateButton("Deactivate Selected", Theme.Danger, 155, 34);
            btnDeact.Location = new Point(710, 82);
            btnDeact.Click += (s, e) =>
            {
                if (_selectedNoticeId == 0) return;
                _repo.SetNoticeActive(_selectedNoticeId, false);
                LoadNotices();
            };

            if (!SessionManager.CanPublishNotices)
            {
                btnPub.Enabled = false;
                btnDeact.Enabled = false;
            }

            form.Controls.Add(btnPub);
            form.Controls.Add(btnDeact);

            gridNotices = new DataGridView { Dock = DockStyle.Fill };
            Theme.StyleDataGrid(gridNotices);
            gridNotices.SelectionChanged += (s, e) =>
            {
                if (gridNotices.CurrentRow == null) return;
                _selectedNoticeId = Convert.ToInt32(gridNotices.CurrentRow.Cells["NoticeID"].Value);
            };

            page.Controls.Add(gridNotices);
            page.Controls.Add(new Panel { Dock = DockStyle.Top, Height = 8 });
            page.Controls.Add(form);
            return page;
        }

        private void LoadAll()
        {
            cmbCPerson.DataSource = _personRepo.GetAllPersonsDropdown();
            cmbCPerson.DisplayMember = "DisplayText";
            cmbCPerson.ValueMember = "PersonID";

            cmbCShop.DataSource = _plazaRepo.GetShopDropdownList(vacantOnly: false);
            cmbCShop.DisplayMember = "DisplayText";
            cmbCShop.ValueMember = "ShopID";

            LoadComplaints();
            LoadNotices();
        }

        private void LoadComplaints()
        {
            gridComplaints.DataSource = _repo.GetComplaints(cmbCFilter.SelectedItem?.ToString() ?? "All");
            Theme.HideColumns(gridComplaints, "PersonID", "ShopID");
        }

        private void LoadNotices()
        {
            gridNotices.DataSource = _repo.GetNotices(activeOnly: false);
        }

        private void BtnAddComplaint_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtCSubject.Text) || string.IsNullOrWhiteSpace(txtCDetails.Text))
            { MessageBox.Show("Subject and details are required."); return; }
            try
            {
                _repo.AddComplaint(Convert.ToInt32(cmbCPerson.SelectedValue), Convert.ToInt32(cmbCShop.SelectedValue),
                    txtCSubject.Text, txtCDetails.Text);
                txtCSubject.Clear(); txtCDetails.Clear();
                LoadComplaints();
                MessageBox.Show("Complaint registered.", "Saved", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex) { MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }

        private void BtnUpdateComplaint_Click(object sender, EventArgs e)
        {
            if (_selectedComplaintId == 0) { MessageBox.Show("Select a complaint row first."); return; }
            try
            {
                _repo.UpdateComplaint(_selectedComplaintId, cmbCStatus.Text, txtCResolution.Text);
                LoadComplaints();
                MessageBox.Show("Complaint status updated.", "Updated", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex) { MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }

        private void BtnPublishNotice_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtNTitle.Text) || string.IsNullOrWhiteSpace(txtNText.Text))
            { MessageBox.Show("Title and notice message are required."); return; }
            if (dtpNExpiry.Value.Date < dtpNIssue.Value.Date)
            { MessageBox.Show("Expiry date must be on or after issue date."); return; }
            try
            {
                _repo.AddNotice(txtNTitle.Text, cmbNType.Text, txtNText.Text, dtpNIssue.Value, dtpNExpiry.Value, SessionManager.CurrentUser?.UserID);
                txtNTitle.Clear(); txtNText.Clear();
                LoadNotices();
                MessageBox.Show("Notice published to dashboard!", "Published", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex) { MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }

        private Label At(Label lbl, int x, int y) { lbl.Location = new Point(x, y); return lbl; }
    }
}
