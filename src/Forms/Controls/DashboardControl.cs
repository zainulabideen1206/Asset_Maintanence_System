using System.Data;
using PlazaManagementSystem.Data;

namespace PlazaManagementSystem.Forms.Controls
{
    public class DashboardControl : UserControl
    {
        private readonly ReportRepository _reportRepo = new ReportRepository();
        private readonly ComplaintNoticeRepository _noticeRepo = new ComplaintNoticeRepository();

        private Label lblTotalShops, lblOccupied, lblVacant, lblMonthlyIncome;
        private Label lblOutstanding, lblOpenRepairs, lblExpiringLeases, lblAvailableStaff;
        private ProgressBar pbOccupancy;
        private Label lblOccupancyPct;
        private DataGridView gridNotices;
        private DataGridView gridUrgentRepairs;
        private DataGridView gridUnpaid;

        public DashboardControl()
        {
            InitializeLayout();
            LoadData();
        }

        private void InitializeLayout()
        {
            Dock = DockStyle.Fill;
            BackColor = Theme.PageBg;
            AutoScroll = true;
            Padding = new Padding(18);

            // Top action bar
            Panel topBar = new Panel { Dock = DockStyle.Top, Height = 36, BackColor = Theme.PageBg };
            Label lblWelcome = new Label
            {
                Text = "Executive Plaza Overview",
                Font = Theme.FontSection,
                ForeColor = Theme.TextDark,
                Location = new Point(0, 6),
                AutoSize = true
            };
            Button btnRefresh = Theme.CreateButton("↻ Refresh", Theme.AccentBlue, 100, 30);
            btnRefresh.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnRefresh.Location = new Point(Width - 110, 0);
            btnRefresh.Click += (s, e) => LoadData();
            topBar.Controls.Add(lblWelcome);
            topBar.Controls.Add(btnRefresh);

            // KPI Cards Flow Panel
            FlowLayoutPanel kpiFlow = new FlowLayoutPanel
            {
                Dock = DockStyle.Top,
                AutoSize = true,
                WrapContents = true,
                Padding = new Padding(0, 8, 0, 4),
                BackColor = Theme.PageBg
            };

            kpiFlow.Controls.Add(Theme.CreateKpiCard("Total Shops", out lblTotalShops, "Active commercial units", Theme.SidebarBg));
            kpiFlow.Controls.Add(Theme.CreateKpiCard("Occupied Shops", out lblOccupied, "With active leases", Theme.Success));
            kpiFlow.Controls.Add(Theme.CreateKpiCard("Vacant Shops", out lblVacant, "Ready for leasing", Theme.AccentBlue));
            kpiFlow.Controls.Add(Theme.CreateKpiCard("This Month Collected", out lblMonthlyIncome, "Payments received", Theme.Primary));
            kpiFlow.Controls.Add(Theme.CreateKpiCard("Outstanding Dues", out lblOutstanding, "Unpaid & partial balance", Theme.Danger));
            kpiFlow.Controls.Add(Theme.CreateKpiCard("Open Repairs", out lblOpenRepairs, "Open / Assigned / In Progress", Theme.Warning));
            kpiFlow.Controls.Add(Theme.CreateKpiCard("Leases Expiring", out lblExpiringLeases, "Within next 45 days", Color.FromArgb(147, 51, 234)));
            kpiFlow.Controls.Add(Theme.CreateKpiCard("Staff Available", out lblAvailableStaff, "On duty today", Theme.PrimaryDark));

            // Occupancy bar card
            Panel occCard = Theme.CreateCardPanel();
            occCard.Dock = DockStyle.Top;
            occCard.Height = 76;
            Label lblOccTitle = Theme.CreateLabel("Shop Occupancy Rate", true);
            lblOccTitle.Location = new Point(14, 10);
            lblOccupancyPct = new Label
            {
                Text = "0%",
                Font = Theme.FontBodyBold,
                ForeColor = Theme.PrimaryDark,
                Location = new Point(180, 10),
                AutoSize = true
            };
            pbOccupancy = new ProgressBar
            {
                Location = new Point(14, 38),
                Width = 600,
                Height = 20,
                Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right,
                Maximum = 100
            };
            occCard.Controls.Add(pbOccupancy);
            occCard.Controls.Add(lblOccupancyPct);
            occCard.Controls.Add(lblOccTitle);

            // Split panel for tables
            TableLayoutPanel tables = new TableLayoutPanel
            {
                Dock = DockStyle.Top,
                Height = 420,
                ColumnCount = 2,
                RowCount = 2,
                Padding = new Padding(0, 12, 0, 0),
                BackColor = Theme.PageBg
            };
            tables.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tables.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tables.RowStyles.Add(new RowStyle(SizeType.Percent, 52F));
            tables.RowStyles.Add(new RowStyle(SizeType.Percent, 48F));

            // Urgent Repairs Card
            Panel repairCard = BuildGridCard("Pending Maintenance Requests", out gridUrgentRepairs);
            // Unpaid Invoices Card
            Panel unpaidCard = BuildGridCard("Unpaid / Partial Invoices", out gridUnpaid);
            // Active Notices Card (spans 2 columns)
            Panel noticeCard = BuildGridCard("Active Plaza Notices", out gridNotices);
            tables.SetColumnSpan(noticeCard, 2);

            tables.Controls.Add(repairCard, 0, 0);
            tables.Controls.Add(unpaidCard, 1, 0);
            tables.Controls.Add(noticeCard, 0, 1);

            Controls.Add(tables);
            Controls.Add(occCard);
            Controls.Add(kpiFlow);
            Controls.Add(topBar);
        }

        private Panel BuildGridCard(string title, out DataGridView grid)
        {
            Panel card = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle,
                Margin = new Padding(0, 0, 10, 10),
                Padding = new Padding(10)
            };
            Label lbl = new Label
            {
                Text = title,
                Font = Theme.FontBodyBold,
                ForeColor = Theme.TextDark,
                Dock = DockStyle.Top,
                Height = 26
            };
            grid = new DataGridView { Dock = DockStyle.Fill };
            Theme.StyleDataGrid(grid);
            grid.CellFormatting += (s, e) =>
            {
                if (e.Value != null)
                    Theme.ColorStatusCell(e, e.Value.ToString());
            };
            card.Controls.Add(grid);
            card.Controls.Add(lbl);
            return card;
        }

        public void LoadData()
        {
            try
            {
                DashboardKpi kpi = _reportRepo.GetDashboardKpis();
                lblTotalShops.Text = kpi.TotalShops.ToString();
                lblOccupied.Text = kpi.OccupiedShops.ToString();
                lblVacant.Text = kpi.VacantShops.ToString();
                lblMonthlyIncome.Text = $"Rs. {kpi.MonthlyCollected:N0}";
                lblOutstanding.Text = $"Rs. {kpi.TotalOutstanding:N0}";
                lblOpenRepairs.Text = kpi.OpenRepairs.ToString();
                lblExpiringLeases.Text = kpi.ExpiringLeases.ToString();
                lblAvailableStaff.Text = kpi.AvailableStaffToday.ToString();

                int pct = kpi.TotalShops == 0 ? 0 : (int)Math.Round(kpi.OccupiedShops * 100.0 / kpi.TotalShops);
                pbOccupancy.Value = Math.Min(100, Math.Max(0, pct));
                lblOccupancyPct.Text = $"{pct}% ({kpi.OccupiedShops} of {kpi.TotalShops} shops occupied • {kpi.MaintenanceShops} under maintenance)";

                gridUrgentRepairs.DataSource = _reportRepo.GetPendingMaintenanceReport();
                Theme.HideColumns(gridUrgentRepairs, "RequestID", "RequestDate", "Description");

                gridUnpaid.DataSource = _reportRepo.GetUnpaidInvoicesReport();
                Theme.HideColumns(gridUnpaid, "Phone", "InvoiceType");

                DataTable notices = _noticeRepo.GetNotices(activeOnly: true);
                gridNotices.DataSource = notices;
                Theme.HideColumns(gridNotices, "NoticeID", "IsActive");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Failed to load dashboard data: " + ex.Message, "Dashboard Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
