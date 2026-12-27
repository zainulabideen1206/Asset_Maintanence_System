using System.Text;

namespace PlazaManagementSystem.Services
{
    // Exports any DataGridView to a CSV file (opens directly in Microsoft Excel).
    public static class CsvExporter
    {
        public static void ExportDataGridView(DataGridView grid, string defaultFileName)
        {
            if (grid == null || grid.Rows.Count == 0)
            {
                MessageBox.Show("No data available to export.", "Export CSV",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            using (SaveFileDialog dlg = new SaveFileDialog())
            {
                dlg.Filter = "CSV Files (*.csv)|*.csv";
                dlg.FileName = $"{defaultFileName}_{DateTime.Now:yyyyMMdd_HHmm}.csv";
                dlg.Title = "Export Report to CSV";

                if (dlg.ShowDialog() != DialogResult.OK)
                    return;

                StringBuilder sb = new StringBuilder();

                // Header row
                List<string> headers = new List<string>();
                foreach (DataGridViewColumn col in grid.Columns)
                {
                    if (col.Visible)
                        headers.Add(EscapeCsv(col.HeaderText));
                }
                sb.AppendLine(string.Join(",", headers));

                // Data rows
                foreach (DataGridViewRow row in grid.Rows)
                {
                    if (row.IsNewRow) continue;
                    List<string> values = new List<string>();
                    foreach (DataGridViewColumn col in grid.Columns)
                    {
                        if (col.Visible)
                        {
                            string cellText = row.Cells[col.Index].Value?.ToString() ?? "";
                            values.Add(EscapeCsv(cellText));
                        }
                    }
                    sb.AppendLine(string.Join(",", values));
                }

                File.WriteAllText(dlg.FileName, sb.ToString(), Encoding.UTF8);

                MessageBox.Show($"Report exported successfully to:\n{dlg.FileName}",
                    "Export Complete", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private static string EscapeCsv(string value)
        {
            if (value.Contains(',') || value.Contains('"') || value.Contains('\n'))
                return "\"" + value.Replace("\"", "\"\"") + "\"";
            return value;
        }
    }
}
