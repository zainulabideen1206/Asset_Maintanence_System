using PlazaManagementSystem.Data;
using PlazaManagementSystem.Services;

namespace PlazaManagementSystem.Forms.Controls
{
    public class UserManagementControl : UserControl
    {
        private readonly AuthRepository _repo = new AuthRepository();

        private DataGridView gridUsers, gridOtpLog;
        private TextBox txtName, txtPhone, txtEmail, txtUsername, txtPassword;
        private ComboBox cmbRole;
        private CheckBox chkActive;
        private int _selectedUserId = 0, _selectedPersonId = 0;

        public UserManagementControl()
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
            tabs.TabPages.Add(BuildUsersTab());
            tabs.TabPages.Add(BuildOtpLogTab());
            Controls.Add(tabs);
        }

        private TabPage BuildUsersTab()
        {
            TabPage page = new TabPage("User Accounts & Roles") { BackColor = Theme.PageBg, Padding = new Padding(10) };

            Panel form = Theme.CreateCardPanel();
            form.Dock = DockStyle.Top;
            form.Height = 160;

            form.Controls.Add(At(Theme.CreateLabel("Full Name *", true), 14, 10));
            txtName = Theme.CreateTextBox(180); txtName.Location = new Point(14, 30); form.Controls.Add(txtName);

            form.Controls.Add(At(Theme.CreateLabel("Phone *", true), 208, 10));
            txtPhone = Theme.CreateTextBox(130); txtPhone.Location = new Point(208, 30); form.Controls.Add(txtPhone);

            form.Controls.Add(At(Theme.CreateLabel("Email (for OTP)", true), 352, 10));
            txtEmail = Theme.CreateTextBox(200); txtEmail.Location = new Point(352, 30); form.Controls.Add(txtEmail);

            form.Controls.Add(At(Theme.CreateLabel("Role *", true), 566, 10));
            cmbRole = Theme.CreateComboBox(140); cmbRole.Location = new Point(566, 30); form.Controls.Add(cmbRole);

            chkActive = new CheckBox { Text = "Account Active", Checked = true, Location = new Point(724, 33), AutoSize = true };
            form.Controls.Add(chkActive);

            form.Controls.Add(At(Theme.CreateLabel("Username *", true), 14, 66));
            txtUsername = Theme.CreateTextBox(180); txtUsername.Location = new Point(14, 86); form.Controls.Add(txtUsername);

            form.Controls.Add(At(Theme.CreateLabel("Password (new / reset)", true), 208, 66));
            txtPassword = Theme.CreateTextBox(200); txtPassword.Location = new Point(208, 86); txtPassword.UseSystemPasswordChar = true; form.Controls.Add(txtPassword);

            Button btnAdd = Theme.CreateButton("Create User", Theme.Primary, 115, 32);
            btnAdd.Location = new Point(14, 118);
            btnAdd.Click += BtnAdd_Click;

            Button btnUpd = Theme.CreateButton("Update User", Theme.AccentBlue, 115, 32);
            btnUpd.Location = new Point(136, 118);
            btnUpd.Click += BtnUpdate_Click;

            Button btnReset = Theme.CreateButton("Reset Password", Theme.Warning, 130, 32);
            btnReset.Location = new Point(258, 118);
            btnReset.Click += BtnResetPass_Click;

            Button btnClear = Theme.CreateButton("Clear", Theme.Muted, 80, 32);
            btnClear.Location = new Point(396, 118);
            btnClear.Click += (s, e) => ClearForm();

            form.Controls.Add(btnAdd); form.Controls.Add(btnUpd); form.Controls.Add(btnReset); form.Controls.Add(btnClear);

            gridUsers = new DataGridView { Dock = DockStyle.Fill };
            Theme.StyleDataGrid(gridUsers);
            gridUsers.CellFormatting += (s, e) => { if (e.Value != null) Theme.ColorStatusCell(e, e.Value.ToString()); };
            gridUsers.SelectionChanged += GridUsers_SelectionChanged;

            page.Controls.Add(gridUsers);
            page.Controls.Add(new Panel { Dock = DockStyle.Top, Height = 8 });
            page.Controls.Add(form);
            return page;
        }

        private TabPage BuildOtpLogTab()
        {
            TabPage page = new TabPage("OTP Verification Audit Log") { BackColor = Theme.PageBg, Padding = new Padding(10) };

            Panel top = new Panel { Dock = DockStyle.Top, Height = 44 };
            Button btnRefresh = Theme.CreateButton("↻ Refresh OTP Log", Theme.AccentBlue, 160, 32);
            btnRefresh.Location = new Point(0, 4);
            btnRefresh.Click += (s, e) => gridOtpLog.DataSource = _repo.GetOtpAuditLog();
            top.Controls.Add(btnRefresh);

            gridOtpLog = new DataGridView { Dock = DockStyle.Fill };
            Theme.StyleDataGrid(gridOtpLog);

            page.Controls.Add(gridOtpLog);
            page.Controls.Add(top);
            return page;
        }

        private void LoadAll()
        {
            cmbRole.DataSource = _repo.GetRoles();
            cmbRole.DisplayMember = "RoleName";
            cmbRole.ValueMember = "RoleID";

            gridUsers.DataSource = _repo.GetAllUsers();
            Theme.HideColumns(gridUsers, "PersonID", "RoleID");

            gridOtpLog.DataSource = _repo.GetOtpAuditLog();
        }

        private void BtnAdd_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtName.Text) || string.IsNullOrWhiteSpace(txtUsername.Text) || !ValidationHelper.IsValidPhone(txtPhone.Text))
            { MessageBox.Show("Name, phone, and username are required."); return; }
            if (!ValidationHelper.IsStrongPassword(txtPassword.Text, out string msg))
            { MessageBox.Show(msg); return; }
            try
            {
                _repo.CreateUser(txtName.Text, txtPhone.Text, txtEmail.Text, txtUsername.Text, txtPassword.Text, Convert.ToInt32(cmbRole.SelectedValue));
                LoadAll(); ClearForm();
                MessageBox.Show("User account created with salted SHA-256 password hash!", "Created", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex) { MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }

        private void BtnUpdate_Click(object sender, EventArgs e)
        {
            if (_selectedUserId == 0) { MessageBox.Show("Select a user first."); return; }
            try
            {
                _repo.UpdateUser(_selectedUserId, _selectedPersonId, txtName.Text, txtPhone.Text, txtEmail.Text, Convert.ToInt32(cmbRole.SelectedValue), chkActive.Checked);
                LoadAll();
                MessageBox.Show("User updated.", "Updated", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex) { MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }

        private void BtnResetPass_Click(object sender, EventArgs e)
        {
            if (_selectedUserId == 0) { MessageBox.Show("Select a user first."); return; }
            if (!ValidationHelper.IsStrongPassword(txtPassword.Text, out string msg))
            { MessageBox.Show(msg); return; }
            try
            {
                _repo.UpdatePassword(_selectedUserId, txtPassword.Text);
                txtPassword.Clear();
                MessageBox.Show("Password reset successfully (stored as salted SHA-256 hash).", "Updated", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex) { MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }

        private void GridUsers_SelectionChanged(object sender, EventArgs e)
        {
            if (gridUsers.CurrentRow == null) return;
            _selectedUserId = Convert.ToInt32(gridUsers.CurrentRow.Cells["UserID"].Value);
            _selectedPersonId = Convert.ToInt32(gridUsers.CurrentRow.Cells["PersonID"].Value);
            txtName.Text = gridUsers.CurrentRow.Cells["FullName"].Value?.ToString();
            txtPhone.Text = gridUsers.CurrentRow.Cells["Phone"].Value?.ToString();
            txtEmail.Text = gridUsers.CurrentRow.Cells["Email"].Value?.ToString();
            txtUsername.Text = gridUsers.CurrentRow.Cells["Username"].Value?.ToString();
            cmbRole.SelectedValue = gridUsers.CurrentRow.Cells["RoleID"].Value;
            chkActive.Checked = Convert.ToBoolean(gridUsers.CurrentRow.Cells["IsActive"].Value);
        }

        private void ClearForm()
        {
            _selectedUserId = 0; _selectedPersonId = 0;
            txtName.Clear(); txtPhone.Clear(); txtEmail.Clear(); txtUsername.Clear(); txtPassword.Clear();
            chkActive.Checked = true;
        }

        private Label At(Label lbl, int x, int y) { lbl.Location = new Point(x, y); return lbl; }
    }
}
