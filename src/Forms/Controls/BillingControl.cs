using System.Data;
using PlazaManagementSystem.Data;
using PlazaManagementSystem.Models;
using PlazaManagementSystem.Services;

namespace PlazaManagementSystem.Forms.Controls
{
    public class BillingControl : UserControl
    {
        private readonly BillingRepository _billingRepo = new BillingRepository();
        private readonly PersonLeaseRepository _leaseRepo = new PersonLeaseRepository();

        // Invoices tab
        private DataGridView gridInvoices;
        private ComboBox cmbLease, cmbInvType, cmbInvFilter;
        private TextBox txtInvNo, txtInvAmount, txtInvDesc, txtInvSearch;
        private DateTimePicker dtpInvDate, dtpDueDate;

        // Payment section on Invoices tab (transactional!)
        private Label lblSelectedInvoice;
        private TextBox txtPayAmount, txtPayRef, txtPayNotes;
        private ComboBox cmbPayMethod;
        private DateTimePicker dtpPayDate;
        private int _selectedInvoiceId = 0;
        private decimal _selectedRemaining = 0m;

        // Payment History tab
        private DataGridView gridPayments;

        public BillingControl()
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
            tabs.TabPages.Add(BuildInvoicesTab());
            tabs.TabPages.Add(BuildPaymentsTab());
            Controls.Add(tabs);
        }

        private TabPage BuildInvoicesTab()
        {
            TabPage page = new TabPage("Invoices & Record Payment") { BackColor = Theme.PageBg, Padding = new Padding(10) };

            // Top: Create Invoice card
            Panel invCard = Theme.CreateCardPanel();
            invCard.Dock = DockStyle.Top;
            invCard.Height = 122;

            invCard.Controls.Add(At(Theme.CreateLabel("Active Lease *", true), 14, 10));
            cmbLease = Theme.CreateComboBox(270);
            cmbLease.Location = new Point(14, 30);
            cmbLease.SelectedIndexChanged += (s, e) =>
            {
                if (cmbLease.SelectedItem is DataRowView drv && cmbInvType.Text == "Rent")
                    txtInvAmount.Text = Convert.ToDecimal(drv["MonthlyRent"]).ToString("0.##");
            };
            invCard.Controls.Add(cmbLease);

            invCard.Controls.Add(At(Theme.CreateLabel("Invoice #", true), 296, 10));
            txtInvNo = Theme.CreateTextBox(130); txtInvNo.Location = new Point(296, 30); invCard.Controls.Add(txtInvNo);

            invCard.Controls.Add(At(Theme.CreateLabel("Type", true), 438, 10));
            cmbInvType = Theme.CreateComboBox(115);
            cmbInvType.Items.AddRange(new object[] { "Rent", "Maintenance", "Utility", "Service", "Other" });
            cmbInvType.SelectedIndex = 0;
            cmbInvType.Location = new Point(438, 30); invCard.Controls.Add(cmbInvType);

            invCard.Controls.Add(At(Theme.CreateLabel("Amount (Rs.) *", true), 565, 10));
            txtInvAmount = Theme.CreateTextBox(110); txtInvAmount.Location = new Point(565, 30); invCard.Controls.Add(txtInvAmount);

            invCard.Controls.Add(At(Theme.CreateLabel("Invoice Date", true), 687, 10));
            dtpInvDate = new DateTimePicker { Location = new Point(687, 30), Width = 105, Format = DateTimePickerFormat.Short }; invCard.Controls.Add(dtpInvDate);

            invCard.Controls.Add(At(Theme.CreateLabel("Due Date", true), 802, 10));
            dtpDueDate = new DateTimePicker { Location = new Point(802, 30), Width = 105, Format = DateTimePickerFormat.Short, Value = DateTime.Today.AddDays(10) }; invCard.Controls.Add(dtpDueDate);

            invCard.Controls.Add(At(Theme.CreateLabel("Description:", true), 14, 74));
            txtInvDesc = Theme.CreateTextBox(290); txtInvDesc.Location = new Point(98, 71); invCard.Controls.Add(txtInvDesc);

            Button btnGen = Theme.CreateButton("Generate Invoice", Theme.Primary, 140, 32);
            btnGen.Location = new Point(402, 68);
            btnGen.Click += BtnGenerateInvoice_Click;
            invCard.Controls.Add(btnGen);

            invCard.Controls.Add(At(Theme.CreateLabel("Search:", true), 560, 74));
            txtInvSearch = Theme.CreateTextBox(140); txtInvSearch.Location = new Point(618, 71);
            txtInvSearch.TextChanged += (s, e) => LoadInvoices();
            invCard.Controls.Add(txtInvSearch);

            cmbInvFilter = Theme.CreateComboBox(110);
            cmbInvFilter.Items.AddRange(new object[] { "All", "Unpaid", "Partial", "Paid", "Overdue" });
            cmbInvFilter.SelectedIndex = 0;
            cmbInvFilter.Location = new Point(770, 70);
            cmbInvFilter.SelectedIndexChanged += (s, e) => LoadInvoices();
            invCard.Controls.Add(cmbInvFilter);

            // Bottom: Record Payment panel (uses SQL Transaction + Polymorphism!)
            Panel payCard = Theme.CreateCardPanel();
            payCard.Dock = DockStyle.Bottom;
            payCard.Height = 112;
            payCard.BackColor = Color.FromArgb(240, 253, 250);

            lblSelectedInvoice = Theme.CreateLabel("Select an unpaid or partial invoice above to record payment.", true, Theme.PrimaryDark);
            lblSelectedInvoice.Location = new Point(14, 10);
            payCard.Controls.Add(lblSelectedInvoice);

            payCard.Controls.Add(At(Theme.CreateLabel("Pay Amount *", true), 14, 38));
            txtPayAmount = Theme.CreateTextBox(120); txtPayAmount.Location = new Point(14, 60); payCard.Controls.Add(txtPayAmount);

            payCard.Controls.Add(At(Theme.CreateLabel("Payment Method", true), 146, 38));
            cmbPayMethod = Theme.CreateComboBox(140);
            cmbPayMethod.Items.AddRange(new object[] { "Cash", "Bank Transfer", "Cheque", "Online Transfer" });
            cmbPayMethod.SelectedIndex = 0;
            cmbPayMethod.Location = new Point(146, 60); payCard.Controls.Add(cmbPayMethod);

            payCard.Controls.Add(At(Theme.CreateLabel("Reference / Cheque #", true), 298, 38));
            txtPayRef = Theme.CreateTextBox(140); txtPayRef.Location = new Point(298, 60); payCard.Controls.Add(txtPayRef);

            payCard.Controls.Add(At(Theme.CreateLabel("Payment Date", true), 450, 38));
            dtpPayDate = new DateTimePicker { Location = new Point(450, 60), Width = 110, Format = DateTimePickerFormat.Short }; payCard.Controls.Add(dtpPayDate);

            payCard.Controls.Add(At(Theme.CreateLabel("Notes", true), 572, 38));
            txtPayNotes = Theme.CreateTextBox(140); txtPayNotes.Location = new Point(572, 60); payCard.Controls.Add(txtPayNotes);

            Button btnPay = Theme.CreateButton("Record Payment & Receipt", Theme.Success, 190, 36);
            btnPay.Location = new Point(724, 54);
            btnPay.Click += BtnRecordPayment_Click;
            payCard.Controls.Add(btnPay);

            // Grid
            gridInvoices = new DataGridView { Dock = DockStyle.Fill };
            Theme.StyleDataGrid(gridInvoices);
            gridInvoices.CellFormatting += (s, e) => { if (e.Value != null) Theme.ColorStatusCell(e, e.Value.ToString()); };
            gridInvoices.SelectionChanged += GridInvoices_SelectionChanged;

            page.Controls.Add(gridInvoices);
            page.Controls.Add(new Panel { Dock = DockStyle.Top, Height = 8 });
            page.Controls.Add(invCard);
            page.Controls.Add(new Panel { Dock = DockStyle.Bottom, Height = 8 });
            page.Controls.Add(payCard);
            return page;
        }

        private TabPage BuildPaymentsTab()
        {
            TabPage page = new TabPage("Payment History & Receipts") { BackColor = Theme.PageBg, Padding = new Padding(10) };

            Panel top = new Panel { Dock = DockStyle.Top, Height = 44 };
            Button btnReceipt = Theme.CreateButton("View Receipt for Selected Payment", Theme.AccentBlue, 250, 34);
            btnReceipt.Location = new Point(0, 4);
            btnReceipt.Click += BtnViewReceipt_Click;
            Button btnExport = Theme.CreateButton("Export CSV", Theme.Primary, 110, 34);
            btnExport.Location = new Point(260, 4);
            btnExport.Click += (s, e) => CsvExporter.ExportDataGridView(gridPayments, "Payments_History");
            top.Controls.Add(btnReceipt);
            top.Controls.Add(btnExport);

            gridPayments = new DataGridView { Dock = DockStyle.Fill };
            Theme.StyleDataGrid(gridPayments);

            page.Controls.Add(gridPayments);
            page.Controls.Add(top);
            return page;
        }

        private void LoadAll()
        {
            cmbLease.DataSource = _leaseRepo.GetActiveLeaseDropdown();
            cmbLease.DisplayMember = "DisplayText";
            cmbLease.ValueMember = "LeaseID";
            txtInvNo.Text = _billingRepo.GenerateNextInvoiceNumber();

            LoadInvoices();
            LoadPayments();
        }

        private void LoadInvoices()
        {
            gridInvoices.DataSource = _billingRepo.GetInvoices(txtInvSearch.Text, cmbInvFilter.SelectedItem?.ToString() ?? "All");
            Theme.HideColumns(gridInvoices, "LeaseID", "Description");
        }

        private void LoadPayments()
        {
            gridPayments.DataSource = _billingRepo.GetPayments();
            Theme.HideColumns(gridPayments, "InvoiceID");
        }

        private void GridInvoices_SelectionChanged(object sender, EventArgs e)
        {
            if (gridInvoices.CurrentRow == null) return;
            _selectedInvoiceId = Convert.ToInt32(gridInvoices.CurrentRow.Cells["InvoiceID"].Value);
            string invNo = gridInvoices.CurrentRow.Cells["InvoiceNumber"].Value?.ToString();
            _selectedRemaining = Convert.ToDecimal(gridInvoices.CurrentRow.Cells["RemainingBalance"].Value);
            string tenant = gridInvoices.CurrentRow.Cells["TenantName"].Value?.ToString();

            lblSelectedInvoice.Text = $"Selected: {invNo} ({tenant})  —  Remaining Balance: Rs. {_selectedRemaining:N2}";
            txtPayAmount.Text = _selectedRemaining > 0 ? _selectedRemaining.ToString("0.##") : "0";
        }

        private void BtnGenerateInvoice_Click(object sender, EventArgs e)
        {
            if (cmbLease.SelectedValue == null) { MessageBox.Show("Select an active lease."); return; }
            if (!ValidationHelper.IsPositiveDecimal(txtInvAmount.Text, out decimal amount))
            { MessageBox.Show("Enter a valid positive invoice amount."); return; }
            if (dtpDueDate.Value.Date < dtpInvDate.Value.Date)
            { MessageBox.Show("Due date must be on or after invoice date."); return; }
            try
            {
                _billingRepo.CreateInvoice(Convert.ToInt32(cmbLease.SelectedValue), txtInvNo.Text,
                    dtpInvDate.Value, dtpDueDate.Value, amount, cmbInvType.Text, txtInvDesc.Text);
                txtInvNo.Text = _billingRepo.GenerateNextInvoiceNumber();
                txtInvDesc.Clear();
                LoadInvoices();
                MessageBox.Show("Invoice generated successfully!", "Invoice Created", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex) { MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }

        private void BtnRecordPayment_Click(object sender, EventArgs e)
        {
            if (_selectedInvoiceId == 0 || _selectedRemaining <= 0)
            {
                MessageBox.Show("Please select an invoice that has a remaining balance.", "Record Payment", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (!ValidationHelper.IsPositiveDecimal(txtPayAmount.Text, out decimal payAmount))
            { MessageBox.Show("Enter a valid positive payment amount."); return; }

            // Polymorphism in action: instantiate concrete PaymentMethodBase subclass!
            PaymentMethodBase method = PaymentMethodBase.Create(cmbPayMethod.Text);
            if (method.RequiresReferenceNumber && string.IsNullOrWhiteSpace(txtPayRef.Text))
            {
                MessageBox.Show($"{method.MethodName} requires a Reference / Cheque Number.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                int paymentId = _billingRepo.RecordPayment(_selectedInvoiceId, dtpPayDate.Value, payAmount,
                    method.MethodName, txtPayRef.Text, SessionManager.Username, txtPayNotes.Text);

                txtPayRef.Clear();
                txtPayNotes.Clear();
                LoadInvoices();
                LoadPayments();

                ShowReceiptDialog(paymentId);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Payment Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnViewReceipt_Click(object sender, EventArgs e)
        {
            if (gridPayments.CurrentRow == null) return;
            int paymentId = Convert.ToInt32(gridPayments.CurrentRow.Cells["PaymentID"].Value);
            ShowReceiptDialog(paymentId);
        }

        private void ShowReceiptDialog(int paymentId)
        {
            DataTable dt = _billingRepo.GetReceiptByPaymentId(paymentId);
            if (dt.Rows.Count == 0) return;
            DataRow r = dt.Rows[0];

            PaymentMethodBase method = PaymentMethodBase.Create(r["PaymentMethod"].ToString());

            string receiptText =
                "====================================================\n" +
                $"          {r["PlazaName"].ToString().ToUpperInvariant()}\n" +
                $"          {r["PlazaAddress"]}\n" +
                "             OFFICIAL PAYMENT RECEIPT\n" +
                "====================================================\n\n" +
                $"Receipt No.   : RCPT-{r["PaymentID"]:00000}\n" +
                $"Payment Date  : {Convert.ToDateTime(r["PaymentDate"]):dd-MMM-yyyy}\n" +
                $"Invoice No.   : {r["InvoiceNumber"]} ({r["InvoiceType"]})\n" +
                $"Shop / Floor  : {r["ShopNumber"]} / {r["FloorName"]}\n" +
                $"Tenant        : {r["TenantName"]} ({r["TenantPhone"]})\n\n" +
                "----------------------------------------------------\n" +
                $"Invoice Total : Rs. {Convert.ToDecimal(r["InvoiceAmount"]):N2}\n" +
                $"Amount Paid   : Rs. {Convert.ToDecimal(r["AmountPaid"]):N2}\n" +
                $"Method        : {r["PaymentMethod"]}\n" +
                $"Reference No. : {(r["ReferenceNo"] == DBNull.Value ? "-" : r["ReferenceNo"])}\n" +
                $"Invoice Status: {r["InvoiceStatus"]}\n" +
                $"Received By   : {r["ReceivedBy"]}\n" +
                "----------------------------------------------------\n" +
                $"{method.GetProcessingNote(r["ReferenceNo"]?.ToString() ?? "")}\n\n" +
                "      Thank you for your timely payment!\n" +
                "====================================================";

            using (Form dlg = new Form())
            {
                dlg.Text = $"Payment Receipt - RCPT-{paymentId:00000}";
                dlg.Size = new Size(500, 460);
                dlg.StartPosition = FormStartPosition.CenterParent;
                dlg.FormBorderStyle = FormBorderStyle.FixedDialog;
                dlg.MaximizeBox = false;

                TextBox txt = new TextBox
                {
                    Multiline = true,
                    ReadOnly = true,
                    Dock = DockStyle.Fill,
                    Font = new Font("Consolas", 9.5F),
                    BackColor = Color.White,
                    Text = receiptText,
                    ScrollBars = ScrollBars.Vertical
                };

                Panel bottom = new Panel { Dock = DockStyle.Bottom, Height = 48, BackColor = Theme.PageBg };
                Button btnSave = Theme.CreateButton("Save Receipt (.txt)", Theme.Primary, 160, 34);
                btnSave.Location = new Point(12, 7);
                btnSave.Click += (s, e) =>
                {
                    using (SaveFileDialog sfd = new SaveFileDialog { Filter = "Text File (*.txt)|*.txt", FileName = $"Receipt_RCPT-{paymentId:00000}.txt" })
                    {
                        if (sfd.ShowDialog() == DialogResult.OK)
                        {
                            File.WriteAllText(sfd.FileName, receiptText);
                            MessageBox.Show("Receipt saved!", "Saved", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }
                    }
                };
                Button btnClose = Theme.CreateButton("Close", Theme.Muted, 90, 34);
                btnClose.Location = new Point(380, 7);
                btnClose.Click += (s, e) => dlg.Close();
                bottom.Controls.Add(btnSave);
                bottom.Controls.Add(btnClose);

                dlg.Controls.Add(txt);
                dlg.Controls.Add(bottom);
                dlg.ShowDialog(this);
            }
        }

        private Label At(Label lbl, int x, int y) { lbl.Location = new Point(x, y); return lbl; }
    }
}
