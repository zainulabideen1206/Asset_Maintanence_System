using PlazaManagementSystem.Data;
using PlazaManagementSystem.Services;

namespace PlazaManagementSystem.Forms.Controls
{
    public class StaffControl : UserControl
    {
        private readonly StaffRepository _repo = new StaffRepository();

        private DataGridView gridStaff, gridAvail;
        private TextBox txtName, txtPhone, txtEmail, txtCnic, txtAddr, txtSalary, txtSearch;
        private ComboBox cmbRole, cmbShift;
        private DateTimePicker dtpHire;
        private CheckBox chkActive;
        private int _selectedStaffId = 0, _selectedPersonId = 0;

        // Availability tab
        private ComboBox cmbAStaff, cmbAStatus;
        private DateTimePicker dtpADate, dtpAStart, dtpAEnd, dtpAFilter;
        private TextBox txtANotes;
        private CheckBox chkFilterDate;

        public StaffControl()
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
            tabs.TabPages.Add(BuildStaffTab());
            tabs.TabPages.Add(BuildAvailabilityTab());
            Controls.Add(tabs);
        }

        private TabPage BuildStaffTab()
        {
            TabPage page = new TabPage("Staff Directory") { BackColor = Theme.PageBg, Padding = new Padding(10) };
            Panel form = Theme.CreateCardPanel();
            form.Dock = DockStyle.Top;
            form.Height = 166;

            form.Controls.Add(At(Theme.CreateLabel("Full Name *", true), 14, 12));
            txtName = Theme.CreateTextBox(170); txtName.Location = new Point(14, 34); form.Controls.Add(txtName);

            form.Controls.Add(At(Theme.CreateLabel("Phone *", true), 196, 12));
            txtPhone = Theme.CreateTextBox(126); txtPhone.Location = new Point(196, 34); form.Controls.Add(txtPhone);

            form.Controls.Add(At(Theme.CreateLabel("Job Role *", true), 334, 12));
            cmbRole = Theme.CreateComboBox(140);
            cmbRole.Items.AddRange(new object[] { "Plumber", "Electrician", "Lift Technician", "HVAC Technician", "Cleaner", "Security", "Accountant", "Supervisor" });
            cmbRole.SelectedIndex = 0;
            cmbRole.Location = new Point(334, 34); form.Controls.Add(cmbRole);

            form.Controls.Add(At(Theme.CreateLabel("Shift", true), 486, 12));
            cmbShift = Theme.CreateComboBox(110);
            cmbShift.Items.AddRange(new object[] { "Morning", "Evening", "Night" });
            cmbShift.SelectedIndex = 0;
            cmbShift.Location = new Point(486, 34); form.Controls.Add(cmbShift);

            form.Controls.Add(At(Theme.CreateLabel("Monthly Salary", true), 608, 12));
            txtSalary = Theme.CreateTextBox(110); txtSalary.Text = "40000"; txtSalary.Location = new Point(608, 34); form.Controls.Add(txtSalary);

            form.Controls.Add(At(Theme.CreateLabel("Hire Date", true), 730, 12));
            dtpHire = new DateTimePicker { Location = new Point(730, 34), Width = 120, Format = DateTimePickerFormat.Short }; form.Controls.Add(dtpHire);

            form.Controls.Add(At(Theme.CreateLabel("Email", true), 14, 68));
            txtEmail = Theme.CreateTextBox(190); txtEmail.Location = new Point(14, 90); form.Controls.Add(txtEmail);

            form.Controls.Add(At(Theme.CreateLabel("CNIC", true), 218, 68));
            txtCnic = Theme.CreateTextBox(140); txtCnic.Location = new Point(218, 90); form.Controls.Add(txtCnic);

            form.Controls.Add(At(Theme.CreateLabel("Address", true), 372, 68));
            txtAddr = Theme.CreateTextBox(346); txtAddr.Location = new Point(372, 90); form.Controls.Add(txtAddr);

            chkActive = new CheckBox { Text = "Active", Checked = true, Location = new Point(732, 92), AutoSize = true };
            form.Controls.Add(chkActive);

            Button btnAdd = Theme.CreateButton("Add Staff", Theme.Primary, 110, 32);
            btnAdd.Location = new Point(14, 124);
            btnAdd.Click += BtnAddStaff_Click;

            Button btnUpdate = Theme.CreateButton("Update Staff", Theme.AccentBlue, 120, 32);
            btnUpdate.Location = new Point(132, 124);
            btnUpdate.Click += BtnUpdateStaff_Click;

            Button btnClear = Theme.CreateButton("Clear", Theme.Muted, 80, 32);
            btnClear.Location = new Point(260, 124);
            btnClear.Click += (s, e) => ClearForm();

            form.Controls.Add(At(Theme.CreateLabel("Search:", true), 460, 130));
            txtSearch = Theme.CreateTextBox(200); txtSearch.Location = new Point(520, 128);
            txtSearch.TextChanged += (s, e) => gridStaff.DataSource = _repo.GetStaff(txtSearch.Text);

            form.Controls.Add(btnAdd); form.Controls.Add(btnUpdate); form.Controls.Add(btnClear); form.Controls.Add(txtSearch);

            gridStaff = new DataGridView { Dock = DockStyle.Fill };
            Theme.StyleDataGrid(gridStaff);
            gridStaff.SelectionChanged += GridStaff_SelectionChanged;

            page.Controls.Add(gridStaff);
            page.Controls.Add(new Panel { Dock = DockStyle.Top, Height = 10 });
            page.Controls.Add(form);
            return page;
        }

        private TabPage BuildAvailabilityTab()
        {
            TabPage page = new TabPage("Availability & Attendance") { BackColor = Theme.PageBg, Padding = new Padding(10) };
            Panel form = Theme.CreateCardPanel();
            form.Dock = DockStyle.Top;
            form.Height = 136;

            form.Controls.Add(At(Theme.CreateLabel("Staff Member *", true), 14, 12));
            cmbAStaff = Theme.CreateComboBox(240); cmbAStaff.Location = new Point(14, 34); form.Controls.Add(cmbAStaff);

            form.Controls.Add(At(Theme.CreateLabel("Work Date", true), 268, 12));
            dtpADate = new DateTimePicker { Location = new Point(268, 34), Width = 120, Format = DateTimePickerFormat.Short }; form.Controls.Add(dtpADate);

            form.Controls.Add(At(Theme.CreateLabel("Shift Start", true), 402, 12));
            dtpAStart = new DateTimePicker { Location = new Point(402, 34), Width = 92, Format = DateTimePickerFormat.Time, ShowUpDown = true, Value = DateTime.Today.AddHours(9) }; form.Controls.Add(dtpAStart);

            form.Controls.Add(At(Theme.CreateLabel("Shift End", true), 506, 12));
            dtpAEnd = new DateTimePicker { Location = new Point(506, 34), Width = 92, Format = DateTimePickerFormat.Time, ShowUpDown = true, Value = DateTime.Today.AddHours(17) }; form.Controls.Add(dtpAEnd);

            form.Controls.Add(At(Theme.CreateLabel("Duty Status *", true), 612, 12));
            cmbAStatus = Theme.CreateComboBox(130);
            cmbAStatus.Items.AddRange(new object[] { "Available", "Busy", "On Leave", "Absent" });
            cmbAStatus.SelectedIndex = 0;
            cmbAStatus.Location = new Point(612, 34); form.Controls.Add(cmbAStatus);

            form.Controls.Add(At(Theme.CreateLabel("Notes:", true), 14, 80));
            txtANotes = Theme.CreateTextBox(320); txtANotes.Location = new Point(66, 77); form.Controls.Add(txtANotes);

            Button btnSave = Theme.CreateButton("Save Attendance / Availability", Theme.Primary, 210, 32);
            btnSave.Location = new Point(402, 74);
            btnSave.Click += BtnSaveAvail_Click;
            form.Controls.Add(btnSave);

            chkFilterDate = new CheckBox { Text = "Filter by date:", Location = new Point(628, 80), AutoSize = true };
            dtpAFilter = new DateTimePicker { Location = new Point(740, 77), Width = 115, Format = DateTimePickerFormat.Short };
            chkFilterDate.CheckedChanged += (s, e) => LoadAvailability();
            dtpAFilter.ValueChanged += (s, e) => { if (chkFilterDate.Checked) LoadAvailability(); };
            form.Controls.Add(chkFilterDate);
            form.Controls.Add(dtpAFilter);

            gridAvail = new DataGridView { Dock = DockStyle.Fill };
            Theme.StyleDataGrid(gridAvail);
            gridAvail.CellFormatting += (s, e) => { if (e.Value != null) Theme.ColorStatusCell(e, e.Value.ToString()); };

            page.Controls.Add(gridAvail);
            page.Controls.Add(new Panel { Dock = DockStyle.Top, Height = 10 });
            page.Controls.Add(form);
            return page;
        }

        private void LoadAll()
        {
            gridStaff.DataSource = _repo.GetStaff();
            Theme.HideColumns(gridStaff, "PersonID");

            cmbAStaff.DataSource = _repo.GetStaffDropdown();
            cmbAStaff.DisplayMember = "DisplayText";
            cmbAStaff.ValueMember = "StaffID";

            LoadAvailability();
        }

        private void LoadAvailability()
        {
            DateTime? filter = chkFilterDate.Checked ? dtpAFilter.Value.Date : null;
            gridAvail.DataSource = _repo.GetAvailability(filter);
            Theme.HideColumns(gridAvail, "StaffID");
        }

        private void BtnAddStaff_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtName.Text) || !ValidationHelper.IsValidPhone(txtPhone.Text))
            { MessageBox.Show("Enter valid staff name and phone number."); return; }
            if (!ValidationHelper.IsNonNegativeDecimal(txtSalary.Text, out decimal salary))
            { MessageBox.Show("Enter valid monthly salary."); return; }
            try
            {
                _repo.AddStaff(txtName.Text, txtPhone.Text, txtEmail.Text, txtCnic.Text, txtAddr.Text,
                    cmbRole.Text, cmbShift.Text, dtpHire.Value, salary);
                LoadAll(); ClearForm();
                MessageBox.Show("Staff member added successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex) { ShowErr(ex); }
        }

        private void BtnUpdateStaff_Click(object sender, EventArgs e)
        {
            if (_selectedStaffId == 0) { MessageBox.Show("Select a staff member first."); return; }
            if (!ValidationHelper.IsNonNegativeDecimal(txtSalary.Text, out decimal salary)) return;
            try
            {
                _repo.UpdateStaff(_selectedStaffId, _selectedPersonId, txtName.Text, txtPhone.Text, txtEmail.Text,
                    txtCnic.Text, txtAddr.Text, cmbRole.Text, cmbShift.Text, dtpHire.Value, salary, chkActive.Checked);
                LoadAll();
                MessageBox.Show("Staff updated successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex) { ShowErr(ex); }
        }

        private void BtnSaveAvail_Click(object sender, EventArgs e)
        {
            if (cmbAStaff.SelectedValue == null) return;
            try
            {
                _repo.SaveAvailability(Convert.ToInt32(cmbAStaff.SelectedValue), dtpADate.Value,
                    dtpAStart.Value.TimeOfDay, dtpAEnd.Value.TimeOfDay, cmbAStatus.Text, txtANotes.Text);
                LoadAvailability();
                MessageBox.Show("Staff availability / attendance saved.", "Saved", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex) { ShowErr(ex); }
        }

        private void GridStaff_SelectionChanged(object sender, EventArgs e)
        {
            if (gridStaff.CurrentRow == null) return;
            _selectedStaffId = Convert.ToInt32(gridStaff.CurrentRow.Cells["StaffID"].Value);
            _selectedPersonId = Convert.ToInt32(gridStaff.CurrentRow.Cells["PersonID"].Value);
            txtName.Text = gridStaff.CurrentRow.Cells["FullName"].Value?.ToString();
            txtPhone.Text = gridStaff.CurrentRow.Cells["Phone"].Value?.ToString();
            txtEmail.Text = gridStaff.CurrentRow.Cells["Email"].Value?.ToString();
            txtCnic.Text = gridStaff.CurrentRow.Cells["CNIC"].Value?.ToString();
            txtAddr.Text = gridStaff.CurrentRow.Cells["Address"].Value?.ToString();
            cmbRole.Text = gridStaff.CurrentRow.Cells["JobRole"].Value?.ToString();
            cmbShift.Text = gridStaff.CurrentRow.Cells["ShiftName"].Value?.ToString();
            txtSalary.Text = gridStaff.CurrentRow.Cells["MonthlySalary"].Value?.ToString();
            dtpHire.Value = Convert.ToDateTime(gridStaff.CurrentRow.Cells["HireDate"].Value);
            chkActive.Checked = Convert.ToBoolean(gridStaff.CurrentRow.Cells["ActiveStatus"].Value);
        }

        private void ClearForm()
        {
            _selectedStaffId = 0; _selectedPersonId = 0;
            txtName.Clear(); txtPhone.Clear(); txtEmail.Clear(); txtCnic.Clear(); txtAddr.Clear(); txtSalary.Text = "40000";
            chkActive.Checked = true;
        }

        private Label At(Label lbl, int x, int y) { lbl.Location = new Point(x, y); return lbl; }
        private void ShowErr(Exception ex) => MessageBox.Show(ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
    }
}
