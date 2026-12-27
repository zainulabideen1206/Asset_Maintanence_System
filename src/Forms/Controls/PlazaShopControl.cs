using System.Data;
using PlazaManagementSystem.Data;

namespace PlazaManagementSystem.Forms.Controls
{
    public class PlazaShopControl : UserControl
    {
        private readonly PlazaRepository _repo = new PlazaRepository();

        // Plaza tab controls
        private DataGridView gridPlazas;
        private TextBox txtPlazaName, txtPlazaAddress, txtPlazaCity, txtPlazaSearch;
        private NumericUpDown numPlazaFloors;
        private CheckBox chkPlazaActive;
        private int _selectedPlazaId = 0;

        // Floor tab controls
        private DataGridView gridFloors;
        private ComboBox cmbFloorPlaza;
        private TextBox txtFloorName;
        private NumericUpDown numFloorNumber;
        private CheckBox chkFloorActive;
        private int _selectedFloorId = 0;

        // Shop tab controls
        private DataGridView gridShops;
        private ComboBox cmbShopFloor, cmbShopCategory, cmbShopStatus, cmbShopFilter;
        private TextBox txtShopNumber, txtShopArea, txtShopSearch;
        private CheckBox chkShopActive;
        private int _selectedShopId = 0;

        public PlazaShopControl()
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
            tabs.TabPages.Add(BuildShopsTab());
            tabs.TabPages.Add(BuildFloorsTab());
            tabs.TabPages.Add(BuildPlazasTab());
            Controls.Add(tabs);
        }

        private TabPage BuildShopsTab()
        {
            TabPage page = new TabPage("Shops") { BackColor = Theme.PageBg, Padding = new Padding(10) };

            Panel form = Theme.CreateCardPanel();
            form.Dock = DockStyle.Top;
            form.Height = 132;

            form.Controls.Add(At(Theme.CreateLabel("Floor *", true), 14, 14));
            cmbShopFloor = Theme.CreateComboBox(200);
            cmbShopFloor.Location = new Point(14, 36);
            form.Controls.Add(cmbShopFloor);

            form.Controls.Add(At(Theme.CreateLabel("Shop No. *", true), 230, 14));
            txtShopNumber = Theme.CreateTextBox(120);
            txtShopNumber.Location = new Point(230, 36);
            form.Controls.Add(txtShopNumber);

            form.Controls.Add(At(Theme.CreateLabel("Area (Sq.Ft) *", true), 366, 14));
            txtShopArea = Theme.CreateTextBox(110);
            txtShopArea.Location = new Point(366, 36);
            form.Controls.Add(txtShopArea);

            form.Controls.Add(At(Theme.CreateLabel("Category *", true), 492, 14));
            cmbShopCategory = Theme.CreateComboBox(160);
            cmbShopCategory.DropDownStyle = ComboBoxStyle.DropDown;
            cmbShopCategory.Items.AddRange(new object[] { "Pharmacy", "Retail", "Clothing Boutique", "Electronics", "Mobile & Tech", "Bank / ATM", "Cafe / Bakery", "IT Office", "Consultancy", "Footwear", "Training Center", "Bookshop", "Other" });
            cmbShopCategory.SelectedIndex = 0;
            cmbShopCategory.Location = new Point(492, 36);
            form.Controls.Add(cmbShopCategory);

            form.Controls.Add(At(Theme.CreateLabel("Status", true), 668, 14));
            cmbShopStatus = Theme.CreateComboBox(130);
            cmbShopStatus.Items.AddRange(new object[] { "Vacant", "Occupied", "Maintenance" });
            cmbShopStatus.SelectedIndex = 0;
            cmbShopStatus.Location = new Point(668, 36);
            form.Controls.Add(cmbShopStatus);

            chkShopActive = new CheckBox { Text = "Active", Checked = true, Location = new Point(814, 38), AutoSize = true, Font = Theme.FontBody };
            form.Controls.Add(chkShopActive);

            Button btnAdd = Theme.CreateButton("Add Shop", Theme.Primary, 110, 32);
            btnAdd.Location = new Point(14, 80);
            btnAdd.Click += BtnAddShop_Click;

            Button btnUpdate = Theme.CreateButton("Update Shop", Theme.AccentBlue, 118, 32);
            btnUpdate.Location = new Point(132, 80);
            btnUpdate.Click += BtnUpdateShop_Click;

            Button btnClear = Theme.CreateButton("Clear", Theme.Muted, 80, 32);
            btnClear.Location = new Point(258, 80);
            btnClear.Click += (s, e) => ClearShopForm();

            form.Controls.Add(At(Theme.CreateLabel("Search:", true), 420, 86));
            txtShopSearch = Theme.CreateTextBox(180);
            txtShopSearch.Location = new Point(480, 84);
            txtShopSearch.TextChanged += (s, e) => LoadShops();

            cmbShopFilter = Theme.CreateComboBox(120);
            cmbShopFilter.Items.AddRange(new object[] { "All", "Vacant", "Occupied", "Maintenance" });
            cmbShopFilter.SelectedIndex = 0;
            cmbShopFilter.Location = new Point(672, 83);
            cmbShopFilter.SelectedIndexChanged += (s, e) => LoadShops();

            form.Controls.Add(btnAdd);
            form.Controls.Add(btnUpdate);
            form.Controls.Add(btnClear);
            form.Controls.Add(txtShopSearch);
            form.Controls.Add(cmbShopFilter);

            gridShops = new DataGridView { Dock = DockStyle.Fill };
            Theme.StyleDataGrid(gridShops);
            gridShops.CellFormatting += (s, e) => { if (e.Value != null) Theme.ColorStatusCell(e, e.Value.ToString()); };
            gridShops.SelectionChanged += GridShops_SelectionChanged;

            Panel spacer = new Panel { Dock = DockStyle.Top, Height = 10 };
            page.Controls.Add(gridShops);
            page.Controls.Add(spacer);
            page.Controls.Add(form);
            return page;
        }

        private TabPage BuildFloorsTab()
        {
            TabPage page = new TabPage("Floors") { BackColor = Theme.PageBg, Padding = new Padding(10) };
            Panel form = Theme.CreateCardPanel();
            form.Dock = DockStyle.Top;
            form.Height = 122;

            form.Controls.Add(At(Theme.CreateLabel("Plaza *", true), 14, 14));
            cmbFloorPlaza = Theme.CreateComboBox(240);
            cmbFloorPlaza.Location = new Point(14, 36);
            form.Controls.Add(cmbFloorPlaza);

            form.Controls.Add(At(Theme.CreateLabel("Floor Name *", true), 270, 14));
            txtFloorName = Theme.CreateTextBox(190);
            txtFloorName.Location = new Point(270, 36);
            form.Controls.Add(txtFloorName);

            form.Controls.Add(At(Theme.CreateLabel("Floor Number", true), 476, 14));
            numFloorNumber = new NumericUpDown { Minimum = -2, Maximum = 50, Value = 0, Location = new Point(476, 36), Width = 90, Font = Theme.FontBody };
            form.Controls.Add(numFloorNumber);

            chkFloorActive = new CheckBox { Text = "Active", Checked = true, Location = new Point(584, 38), AutoSize = true };
            form.Controls.Add(chkFloorActive);

            Button btnAdd = Theme.CreateButton("Add Floor", Theme.Primary, 110, 32);
            btnAdd.Location = new Point(14, 76);
            btnAdd.Click += BtnAddFloor_Click;

            Button btnUpdate = Theme.CreateButton("Update Floor", Theme.AccentBlue, 118, 32);
            btnUpdate.Location = new Point(132, 76);
            btnUpdate.Click += BtnUpdateFloor_Click;

            Button btnClear = Theme.CreateButton("Clear", Theme.Muted, 80, 32);
            btnClear.Location = new Point(258, 76);
            btnClear.Click += (s, e) => { _selectedFloorId = 0; txtFloorName.Clear(); numFloorNumber.Value = 0; chkFloorActive.Checked = true; };

            form.Controls.Add(btnAdd);
            form.Controls.Add(btnUpdate);
            form.Controls.Add(btnClear);

            gridFloors = new DataGridView { Dock = DockStyle.Fill };
            Theme.StyleDataGrid(gridFloors);
            gridFloors.SelectionChanged += GridFloors_SelectionChanged;

            page.Controls.Add(gridFloors);
            page.Controls.Add(new Panel { Dock = DockStyle.Top, Height = 10 });
            page.Controls.Add(form);
            return page;
        }

        private TabPage BuildPlazasTab()
        {
            TabPage page = new TabPage("Plazas") { BackColor = Theme.PageBg, Padding = new Padding(10) };
            Panel form = Theme.CreateCardPanel();
            form.Dock = DockStyle.Top;
            form.Height = 128;

            form.Controls.Add(At(Theme.CreateLabel("Plaza Name *", true), 14, 14));
            txtPlazaName = Theme.CreateTextBox(220);
            txtPlazaName.Location = new Point(14, 36);
            form.Controls.Add(txtPlazaName);

            form.Controls.Add(At(Theme.CreateLabel("Address *", true), 250, 14));
            txtPlazaAddress = Theme.CreateTextBox(250);
            txtPlazaAddress.Location = new Point(250, 36);
            form.Controls.Add(txtPlazaAddress);

            form.Controls.Add(At(Theme.CreateLabel("City", true), 516, 14));
            txtPlazaCity = Theme.CreateTextBox(120);
            txtPlazaCity.Text = "Lahore";
            txtPlazaCity.Location = new Point(516, 36);
            form.Controls.Add(txtPlazaCity);

            form.Controls.Add(At(Theme.CreateLabel("Floors", true), 652, 14));
            numPlazaFloors = new NumericUpDown { Minimum = 1, Maximum = 50, Value = 4, Width = 70, Location = new Point(652, 36), Font = Theme.FontBody };
            form.Controls.Add(numPlazaFloors);

            chkPlazaActive = new CheckBox { Text = "Active", Checked = true, Location = new Point(738, 38), AutoSize = true };
            form.Controls.Add(chkPlazaActive);

            Button btnAdd = Theme.CreateButton("Add Plaza", Theme.Primary, 110, 32);
            btnAdd.Location = new Point(14, 78);
            btnAdd.Click += BtnAddPlaza_Click;

            Button btnUpdate = Theme.CreateButton("Update Plaza", Theme.AccentBlue, 118, 32);
            btnUpdate.Location = new Point(132, 78);
            btnUpdate.Click += BtnUpdatePlaza_Click;

            Button btnClear = Theme.CreateButton("Clear", Theme.Muted, 80, 32);
            btnClear.Location = new Point(258, 78);
            btnClear.Click += (s, e) => { _selectedPlazaId = 0; txtPlazaName.Clear(); txtPlazaAddress.Clear(); txtPlazaCity.Text = "Lahore"; numPlazaFloors.Value = 4; chkPlazaActive.Checked = true; };

            form.Controls.Add(At(Theme.CreateLabel("Search:", true), 420, 84));
            txtPlazaSearch = Theme.CreateTextBox(200);
            txtPlazaSearch.Location = new Point(480, 82);
            txtPlazaSearch.TextChanged += (s, e) => gridPlazas.DataSource = _repo.GetPlazas(txtPlazaSearch.Text);

            form.Controls.Add(btnAdd);
            form.Controls.Add(btnUpdate);
            form.Controls.Add(btnClear);
            form.Controls.Add(txtPlazaSearch);

            gridPlazas = new DataGridView { Dock = DockStyle.Fill };
            Theme.StyleDataGrid(gridPlazas);
            gridPlazas.SelectionChanged += GridPlazas_SelectionChanged;

            page.Controls.Add(gridPlazas);
            page.Controls.Add(new Panel { Dock = DockStyle.Top, Height = 10 });
            page.Controls.Add(form);
            return page;
        }

        private void LoadAll()
        {
            DataTable plazas = _repo.GetPlazas();
            gridPlazas.DataSource = plazas;

            cmbFloorPlaza.DataSource = plazas.Copy();
            cmbFloorPlaza.DisplayMember = "PlazaName";
            cmbFloorPlaza.ValueMember = "PlazaID";

            DataTable floors = _repo.GetFloors();
            gridFloors.DataSource = floors;
            Theme.HideColumns(gridFloors, "PlazaID");

            DataTable floorDrop = floors.Copy();
            floorDrop.Columns.Add("Display", typeof(string), "PlazaName + ' - ' + FloorName");
            cmbShopFloor.DataSource = floorDrop;
            cmbShopFloor.DisplayMember = "Display";
            cmbShopFloor.ValueMember = "FloorID";

            LoadShops();
        }

        private void LoadShops()
        {
            gridShops.DataSource = _repo.GetShops(txtShopSearch.Text, cmbShopFilter.SelectedItem?.ToString() ?? "All");
            Theme.HideColumns(gridShops, "FloorID");
        }

        private void BtnAddPlaza_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtPlazaName.Text) || string.IsNullOrWhiteSpace(txtPlazaAddress.Text))
            {
                MessageBox.Show("Plaza name and address are required.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            try
            {
                _repo.AddPlaza(txtPlazaName.Text, txtPlazaAddress.Text, txtPlazaCity.Text, (int)numPlazaFloors.Value);
                LoadAll();
                MessageBox.Show("Plaza added successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex) { ShowErr(ex); }
        }

        private void BtnUpdatePlaza_Click(object sender, EventArgs e)
        {
            if (_selectedPlazaId == 0) { MessageBox.Show("Select a plaza from the grid first."); return; }
            try
            {
                _repo.UpdatePlaza(_selectedPlazaId, txtPlazaName.Text, txtPlazaAddress.Text, txtPlazaCity.Text, (int)numPlazaFloors.Value, chkPlazaActive.Checked);
                LoadAll();
                MessageBox.Show("Plaza updated successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex) { ShowErr(ex); }
        }

        private void BtnAddFloor_Click(object sender, EventArgs e)
        {
            if (cmbFloorPlaza.SelectedValue == null || string.IsNullOrWhiteSpace(txtFloorName.Text))
            {
                MessageBox.Show("Please select a plaza and enter floor name.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            try
            {
                _repo.AddFloor(Convert.ToInt32(cmbFloorPlaza.SelectedValue), txtFloorName.Text, (int)numFloorNumber.Value);
                LoadAll();
                MessageBox.Show("Floor added successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex) { ShowErr(ex); }
        }

        private void BtnUpdateFloor_Click(object sender, EventArgs e)
        {
            if (_selectedFloorId == 0) { MessageBox.Show("Select a floor from the grid first."); return; }
            try
            {
                _repo.UpdateFloor(_selectedFloorId, Convert.ToInt32(cmbFloorPlaza.SelectedValue), txtFloorName.Text, (int)numFloorNumber.Value, chkFloorActive.Checked);
                LoadAll();
                MessageBox.Show("Floor updated successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex) { ShowErr(ex); }
        }

        private void BtnAddShop_Click(object sender, EventArgs e)
        {
            if (cmbShopFloor.SelectedValue == null || string.IsNullOrWhiteSpace(txtShopNumber.Text))
            {
                MessageBox.Show("Please select a floor and enter shop number.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (!decimal.TryParse(txtShopArea.Text, out decimal area) || area <= 0)
            {
                MessageBox.Show("Enter a valid positive shop area in Sq.Ft.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            try
            {
                _repo.AddShop(Convert.ToInt32(cmbShopFloor.SelectedValue), txtShopNumber.Text, area, cmbShopCategory.Text, cmbShopStatus.Text);
                LoadShops();
                ClearShopForm();
                MessageBox.Show("Shop added successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex) { ShowErr(ex); }
        }

        private void BtnUpdateShop_Click(object sender, EventArgs e)
        {
            if (_selectedShopId == 0) { MessageBox.Show("Select a shop from the grid first."); return; }
            if (!decimal.TryParse(txtShopArea.Text, out decimal area) || area <= 0)
            {
                MessageBox.Show("Enter a valid positive shop area.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            try
            {
                _repo.UpdateShop(_selectedShopId, Convert.ToInt32(cmbShopFloor.SelectedValue), txtShopNumber.Text, area, cmbShopCategory.Text, cmbShopStatus.Text, chkShopActive.Checked);
                LoadShops();
                MessageBox.Show("Shop updated successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex) { ShowErr(ex); }
        }

        private void GridPlazas_SelectionChanged(object sender, EventArgs e)
        {
            if (gridPlazas.CurrentRow == null) return;
            _selectedPlazaId = Convert.ToInt32(gridPlazas.CurrentRow.Cells["PlazaID"].Value);
            txtPlazaName.Text = gridPlazas.CurrentRow.Cells["PlazaName"].Value?.ToString();
            txtPlazaAddress.Text = gridPlazas.CurrentRow.Cells["Address"].Value?.ToString();
            txtPlazaCity.Text = gridPlazas.CurrentRow.Cells["City"].Value?.ToString();
            numPlazaFloors.Value = Convert.ToDecimal(gridPlazas.CurrentRow.Cells["TotalFloors"].Value);
            chkPlazaActive.Checked = Convert.ToBoolean(gridPlazas.CurrentRow.Cells["IsActive"].Value);
        }

        private void GridFloors_SelectionChanged(object sender, EventArgs e)
        {
            if (gridFloors.CurrentRow == null) return;
            _selectedFloorId = Convert.ToInt32(gridFloors.CurrentRow.Cells["FloorID"].Value);
            cmbFloorPlaza.SelectedValue = gridFloors.CurrentRow.Cells["PlazaID"].Value;
            txtFloorName.Text = gridFloors.CurrentRow.Cells["FloorName"].Value?.ToString();
            numFloorNumber.Value = Convert.ToDecimal(gridFloors.CurrentRow.Cells["FloorNumber"].Value);
            chkFloorActive.Checked = Convert.ToBoolean(gridFloors.CurrentRow.Cells["IsActive"].Value);
        }

        private void GridShops_SelectionChanged(object sender, EventArgs e)
        {
            if (gridShops.CurrentRow == null) return;
            _selectedShopId = Convert.ToInt32(gridShops.CurrentRow.Cells["ShopID"].Value);
            cmbShopFloor.SelectedValue = gridShops.CurrentRow.Cells["FloorID"].Value;
            txtShopNumber.Text = gridShops.CurrentRow.Cells["ShopNumber"].Value?.ToString();
            txtShopArea.Text = gridShops.CurrentRow.Cells["AreaSqFt"].Value?.ToString();
            cmbShopCategory.Text = gridShops.CurrentRow.Cells["ShopCategory"].Value?.ToString();
            cmbShopStatus.Text = gridShops.CurrentRow.Cells["ShopStatus"].Value?.ToString();
            chkShopActive.Checked = Convert.ToBoolean(gridShops.CurrentRow.Cells["IsActive"].Value);
        }

        private void ClearShopForm()
        {
            _selectedShopId = 0;
            txtShopNumber.Clear();
            txtShopArea.Clear();
            cmbShopStatus.SelectedIndex = 0;
            chkShopActive.Checked = true;
        }

        private Label At(Label lbl, int x, int y) { lbl.Location = new Point(x, y); return lbl; }
        private void ShowErr(Exception ex) => MessageBox.Show(ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
    }
}
