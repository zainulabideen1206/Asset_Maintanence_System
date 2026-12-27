using System.Drawing;

namespace PlazaManagementSystem.Forms
{
    // Centralized UI theme helper so every form and control shares a modern, consistent look.
    public static class Theme
    {
        public static readonly Color SidebarBg = Color.FromArgb(21, 34, 56);
        public static readonly Color SidebarHover = Color.FromArgb(34, 53, 84);
        public static readonly Color SidebarActive = Color.FromArgb(13, 148, 136);
        public static readonly Color SidebarText = Color.FromArgb(226, 232, 240);

        public static readonly Color PageBg = Color.FromArgb(244, 246, 249);
        public static readonly Color CardBg = Color.White;
        public static readonly Color BorderColor = Color.FromArgb(218, 224, 232);

        public static readonly Color Primary = Color.FromArgb(13, 148, 136);
        public static readonly Color PrimaryDark = Color.FromArgb(15, 118, 110);
        public static readonly Color AccentBlue = Color.FromArgb(37, 99, 235);
        public static readonly Color Warning = Color.FromArgb(217, 119, 6);
        public static readonly Color Danger = Color.FromArgb(220, 38, 38);
        public static readonly Color Success = Color.FromArgb(22, 163, 74);
        public static readonly Color Muted = Color.FromArgb(100, 116, 139);
        public static readonly Color TextDark = Color.FromArgb(30, 41, 59);

        public static readonly Font FontTitle = new Font("Segoe UI", 16F, FontStyle.Bold);
        public static readonly Font FontSection = new Font("Segoe UI", 11F, FontStyle.Bold);
        public static readonly Font FontBody = new Font("Segoe UI", 9.5F, FontStyle.Regular);
        public static readonly Font FontBodyBold = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        public static readonly Font FontSmall = new Font("Segoe UI", 8.5F, FontStyle.Regular);

        public static Button CreateButton(string text, Color backColor, int width = 120, int height = 34)
        {
            Button btn = new Button
            {
                Text = text,
                BackColor = backColor,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = FontBodyBold,
                Width = width,
                Height = height,
                Cursor = Cursors.Hand
            };
            btn.FlatAppearance.BorderSize = 0;
            return btn;
        }

        public static Label CreateLabel(string text, bool bold = false, Color? color = null)
        {
            return new Label
            {
                Text = text,
                AutoSize = true,
                Font = bold ? FontBodyBold : FontBody,
                ForeColor = color ?? TextDark
            };
        }

        public static TextBox CreateTextBox(int width = 200, bool readOnly = false)
        {
            return new TextBox
            {
                Width = width,
                Font = FontBody,
                BorderStyle = BorderStyle.FixedSingle,
                ReadOnly = readOnly,
                BackColor = readOnly ? Color.FromArgb(241, 245, 249) : Color.White
            };
        }

        public static ComboBox CreateComboBox(int width = 200)
        {
            return new ComboBox
            {
                Width = width,
                Font = FontBody,
                DropDownStyle = ComboBoxStyle.DropDownList,
                FlatStyle = FlatStyle.Standard
            };
        }

        public static Panel CreateCardPanel()
        {
            Panel p = new Panel
            {
                BackColor = CardBg,
                BorderStyle = BorderStyle.FixedSingle,
                Padding = new Padding(14)
            };
            return p;
        }

        public static void StyleDataGrid(DataGridView grid)
        {
            grid.BackgroundColor = Color.White;
            grid.BorderStyle = BorderStyle.FixedSingle;
            grid.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            grid.GridColor = Color.FromArgb(229, 234, 240);
            grid.RowHeadersVisible = false;
            grid.AllowUserToAddRows = false;
            grid.AllowUserToDeleteRows = false;
            grid.AllowUserToResizeRows = false;
            grid.ReadOnly = true;
            grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            grid.MultiSelect = false;
            grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            grid.EnableHeadersVisualStyles = false;

            grid.ColumnHeadersDefaultCellStyle.BackColor = SidebarBg;
            grid.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            grid.ColumnHeadersDefaultCellStyle.Font = FontBodyBold;
            grid.ColumnHeadersDefaultCellStyle.Padding = new Padding(6, 4, 6, 4);
            grid.ColumnHeadersHeight = 36;
            grid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;

            grid.DefaultCellStyle.Font = FontBody;
            grid.DefaultCellStyle.ForeColor = TextDark;
            grid.DefaultCellStyle.SelectionBackColor = Color.FromArgb(204, 251, 241);
            grid.DefaultCellStyle.SelectionForeColor = TextDark;
            grid.DefaultCellStyle.Padding = new Padding(4, 2, 4, 2);

            grid.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(248, 250, 252);
            grid.RowTemplate.Height = 30;
        }

        public static void HideColumns(DataGridView grid, params string[] columnNames)
        {
            foreach (string col in columnNames)
            {
                if (grid.Columns.Contains(col))
                    grid.Columns[col].Visible = false;
            }
        }

        public static void ColorStatusCell(DataGridViewCellFormattingEventArgs e, string value)
        {
            if (string.IsNullOrWhiteSpace(value)) return;
            switch (value.Trim())
            {
                case "Occupied":
                case "Active":
                case "Paid":
                case "Completed":
                case "Resolved":
                case "Available":
                case "True":
                    e.CellStyle.ForeColor = Color.FromArgb(21, 128, 61);
                    e.CellStyle.Font = FontBodyBold;
                    break;
                case "Vacant":
                case "Assigned":
                case "Under Review":
                case "Partial":
                    e.CellStyle.ForeColor = Color.FromArgb(37, 99, 235);
                    e.CellStyle.Font = FontBodyBold;
                    break;
                case "Maintenance":
                case "In Progress":
                case "High":
                case "Busy":
                case "On Leave":
                    e.CellStyle.ForeColor = Color.FromArgb(180, 83, 9);
                    e.CellStyle.Font = FontBodyBold;
                    break;
                case "Overdue":
                case "Unpaid":
                case "Urgent":
                case "Absent":
                case "Terminated":
                case "Cancelled":
                case "Expired":
                case "False":
                    e.CellStyle.ForeColor = Color.FromArgb(185, 28, 28);
                    e.CellStyle.Font = FontBodyBold;
                    break;
            }
        }

        public static Panel CreateKpiCard(string title, out Label valueLabel, string subtitle, Color accentColor, int width = 205, int height = 104)
        {
            Panel card = new Panel
            {
                Width = width,
                Height = height,
                BackColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle,
                Margin = new Padding(0, 0, 12, 12)
            };

            Panel stripe = new Panel
            {
                Dock = DockStyle.Left,
                Width = 5,
                BackColor = accentColor
            };

            Label lblTitle = new Label
            {
                Text = title.ToUpperInvariant(),
                Font = new Font("Segoe UI", 8F, FontStyle.Bold),
                ForeColor = Muted,
                Location = new Point(16, 12),
                AutoSize = true
            };

            valueLabel = new Label
            {
                Text = "0",
                Font = new Font("Segoe UI", 17F, FontStyle.Bold),
                ForeColor = TextDark,
                Location = new Point(15, 34),
                AutoSize = true
            };

            Label lblSub = new Label
            {
                Text = subtitle,
                Font = FontSmall,
                ForeColor = Muted,
                Location = new Point(16, 74),
                AutoSize = true
            };

            card.Controls.Add(lblSub);
            card.Controls.Add(valueLabel);
            card.Controls.Add(lblTitle);
            card.Controls.Add(stripe);
            return card;
        }
    }
}
