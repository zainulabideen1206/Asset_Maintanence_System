using System.Data;
using PlazaManagementSystem.Data;
using PlazaManagementSystem.Services;

namespace PlazaManagementSystem.Forms.Controls
{
    public class ReportsControl : UserControl
    {
        private readonly ReportRepository _repo = new ReportRepository();
        private ComboBox cmbReport;
        private DataGridView gridReport;
        private Label lblSummary;

        public ReportsControl()
        {
            InitializeLayout();
            RunSelectedReport();
        }

        private void InitializeLayout()
        {
            Dock = DockStyle.Fill;
            BackColor = Theme.PageBg;
            Padding = new Padding(16);

            Panel topCard = Theme.CreateCardPanel();
            topCard.Dock = DockStyle.Top;
            topCard.Height = 68;

            Label lbl = Theme.CreateLabel("Select Management Report:", true);
            lbl.Location = new Point(14, 22);
            topCard.Controls.Add(lbl);

            cmbReport = Theme.CreateComboBox(310);
            cmbReport.Location = new Point(200, 19);
            cmbReport.Items.AddRange(new object[]
            {
                "Shop Occupancy Summary (All Shops)",
                "Vacant Shops Available for Lease",
                "Lease Expiries (Next 60 Days)",
                "Monthly Collections Summary",
                "Unpaid & Partial Invoices (Pending Dues)",
                "Today's Staff Duty & Availability",
                "Pending Maintenance & Repair Jobs"
            });
            cmbReport.SelectedIndex = 0;
            cmbReport.SelectedIndexChanged += (s, e) => RunSelectedReport();
            topCard.Controls.Add(cmbReport);

            Button btnRun = Theme.CreateButton("↻ Generate", Theme.AccentBlue, 110, 32);
            btnRun.Location = new Point(526, 17);
            btnRun.Click += (s, e) => RunSelectedReport();
            topCard.Controls.Add(btnRun);

            Button btnExport = Theme.CreateButton("Export to CSV (Excel)", Theme.Primary, 170, 32);
            btnExport.Location = new Point(648, 17);
            btnExport.Click += (s, e) => CsvExporter.ExportDataGridView(gridReport, "PlazaReport");
            topCard.Controls.Add(btnExport);

            Panel summaryBar = new Panel
            {
                Dock = DockStyle.Bottom,
                Height = 40,
                BackColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle,
                Padding = new Padding(12, 10, 12, 6)
            };
            lblSummary = Theme.CreateLabel("Total Rows: 0", true, Theme.PrimaryDark);
            lblSummary.Dock = DockStyle.Fill;
            summaryBar.Controls.Add(lblSummary);

            gridReport = new DataGridView { Dock = DockStyle.Fill };
            Theme.StyleDataGrid(gridReport);
            gridReport.CellFormatting += (s, e) => { if (e.Value != null) Theme.ColorStatusCell(e, e.Value.ToString()); };

            Controls.Add(gridReport);
            Controls.Add(new Panel { Dock = DockStyle.Top, Height = 10 });
            Controls.Add(topCard);
            Controls.Add(summaryBar);
        }

        private void RunSelectedReport()
        {
            try
            {
                DataTable dt = null;
                switch (cmbReport.SelectedIndex)
                {
                    case 0: dt = _repo.GetShopOccupancyReport(); break;
                    case 1: dt = _repo.GetVacantShopsReport(); break;
                    case 2: dt = _repo.GetLeaseExpiryReport(60); break;
                    case 3: dt = _repo.GetMonthlyCollectionsReport(); break;
                    case 4: dt = _repo.GetUnpaidInvoicesReport(); break;
                    case 5: dt = _repo.GetStaffDutyReport(); break;
                    case 6: dt = _repo.GetPendingMaintenanceReport(); break;
                }

                gridReport.DataSource = dt;
                int count = dt?.Rows.Count ?? 0;

                if (cmbReport.SelectedIndex == 3 && dt != null)
                {
                    decimal total = 0;
                    foreach (DataRow r in dt.Rows) total += Convert.ToDecimal(r["TotalCollected"]);
                    lblSummary.Text = $"Records: {count}   |   Grand Total Collected: Rs. {total:N2}";
                }
                else if (cmbReport.SelectedIndex == 4 && dt != null)
                {
                    decimal totalDue = 0;
                    foreach (DataRow r in dt.Rows) totalDue += Convert.ToDecimal(r["RemainingBalance"]);
                    lblSummary.Text = $"Unpaid Invoices: {count}   |   Total Remaining Balance: Rs. {totalDue:N2}";
                }
                else
                {
                    lblSummary.Text = $"Report: {cmbReport.Text}   |   Total Records: {count}";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Failed to generate report: " + ex.Message, "Report Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
