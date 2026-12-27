using System.Data;
using Microsoft.Data.SqlClient;

namespace PlazaManagementSystem.Data
{
    public class BillingRepository
    {
        public DataTable GetInvoices(string search = "", string statusFilter = "All")
        {
            // Dynamic balance calculation: Invoice.Amount - SUM(Payment.AmountPaid)
            string sql = @"
                SELECT
                    i.InvoiceID,
                    i.InvoiceNumber,
                    s.ShopNumber,
                    p.FullName AS TenantName,
                    i.InvoiceType,
                    i.InvoiceDate,
                    i.DueDate,
                    i.Amount,
                    ISNULL(SUM(pay.AmountPaid), 0) AS TotalPaid,
                    i.Amount - ISNULL(SUM(pay.AmountPaid), 0) AS RemainingBalance,
                    i.InvoiceStatus,
                    i.Description,
                    i.LeaseID
                FROM Invoice i
                INNER JOIN Lease l ON i.LeaseID = l.LeaseID
                INNER JOIN Shop s ON l.ShopID = s.ShopID
                INNER JOIN Tenant t ON l.TenantID = t.TenantID
                INNER JOIN Person p ON t.TenantID = p.PersonID
                LEFT JOIN Payment pay ON i.InvoiceID = pay.InvoiceID
                WHERE (@Search = '' OR i.InvoiceNumber LIKE '%' + @Search + '%' OR s.ShopNumber LIKE '%' + @Search + '%' OR p.FullName LIKE '%' + @Search + '%')
                  AND (@Status = 'All' OR i.InvoiceStatus = @Status)
                GROUP BY i.InvoiceID, i.InvoiceNumber, s.ShopNumber, p.FullName, i.InvoiceType,
                         i.InvoiceDate, i.DueDate, i.Amount, i.InvoiceStatus, i.Description, i.LeaseID
                ORDER BY i.InvoiceID DESC";

            return DbConnection.ExecuteQuery(sql,
                DbConnection.Param("@Search", search?.Trim() ?? ""),
                DbConnection.Param("@Status", statusFilter));
        }

        public string GenerateNextInvoiceNumber()
        {
            object scalar = DbConnection.ExecuteScalar("SELECT ISNULL(MAX(InvoiceID), 0) + 1001 FROM Invoice");
            int nextNum = Convert.ToInt32(scalar);
            return $"INV-{DateTime.Now.Year}-{nextNum}";
        }

        public void CreateInvoice(int leaseId, string invoiceNumber, DateTime invoiceDate, DateTime dueDate,
                                  decimal amount, string invoiceType, string description)
        {
            string status = dueDate.Date < DateTime.Today ? "Overdue" : "Unpaid";
            string sql = @"
                INSERT INTO Invoice (LeaseID, InvoiceNumber, InvoiceDate, DueDate, Amount, InvoiceType, InvoiceStatus, Description)
                VALUES (@LeaseID, @InvNo, @InvDate, @DueDate, @Amount, @Type, @Status, @Desc)";

            DbConnection.ExecuteNonQuery(sql,
                DbConnection.Param("@LeaseID", leaseId),
                DbConnection.Param("@InvNo", invoiceNumber.Trim()),
                DbConnection.Param("@InvDate", invoiceDate.Date),
                DbConnection.Param("@DueDate", dueDate.Date),
                DbConnection.Param("@Amount", amount),
                DbConnection.Param("@Type", invoiceType),
                DbConnection.Param("@Status", status),
                DbConnection.Param("@Desc", string.IsNullOrWhiteSpace(description) ? DBNull.Value : description.Trim()));
        }

        // Uses SQL TRANSACTION (exact requirement from Proposal Page 5!)
        // Inserts Payment row, recalculates total paid, and updates InvoiceStatus atomically.
        public int RecordPayment(int invoiceId, DateTime paymentDate, decimal amountPaid,
                                 string paymentMethod, string referenceNo, string receivedBy, string notes)
        {
            using (SqlConnection con = DbConnection.GetConnection())
            {
                con.Open();
                using (SqlTransaction tx = con.BeginTransaction())
                {
                    try
                    {
                        decimal invoiceAmount;
                        decimal alreadyPaid;
                        DateTime dueDate;

                        using (SqlCommand cmdCheck = new SqlCommand(@"
                            SELECT i.Amount, i.DueDate, ISNULL(SUM(p.AmountPaid), 0) AS Paid
                            FROM Invoice i
                            LEFT JOIN Payment p ON i.InvoiceID = p.InvoiceID
                            WHERE i.InvoiceID = @InvoiceID
                            GROUP BY i.Amount, i.DueDate", con, tx))
                        {
                            cmdCheck.Parameters.AddWithValue("@InvoiceID", invoiceId);
                            using (SqlDataReader rdr = cmdCheck.ExecuteReader())
                            {
                                if (!rdr.Read())
                                    throw new InvalidOperationException("Invoice not found.");

                                invoiceAmount = Convert.ToDecimal(rdr["Amount"]);
                                dueDate = Convert.ToDateTime(rdr["DueDate"]);
                                alreadyPaid = Convert.ToDecimal(rdr["Paid"]);
                            }
                        }

                        decimal remaining = invoiceAmount - alreadyPaid;
                        if (amountPaid <= 0)
                            throw new ArgumentException("Payment amount must be greater than zero.");
                        if (amountPaid > remaining)
                            throw new ArgumentException($"Payment exceeds remaining balance (Rs. {remaining:N2}).");

                        int newPaymentId;
                        using (SqlCommand cmdIns = new SqlCommand(@"
                            INSERT INTO Payment (InvoiceID, PaymentDate, AmountPaid, PaymentMethod, ReferenceNo, ReceivedBy, Notes)
                            OUTPUT INSERTED.PaymentID
                            VALUES (@InvoiceID, @PayDate, @Amount, @Method, @Ref, @ReceivedBy, @Notes)", con, tx))
                        {
                            cmdIns.Parameters.AddWithValue("@InvoiceID", invoiceId);
                            cmdIns.Parameters.AddWithValue("@PayDate", paymentDate.Date);
                            cmdIns.Parameters.AddWithValue("@Amount", amountPaid);
                            cmdIns.Parameters.AddWithValue("@Method", paymentMethod);
                            cmdIns.Parameters.AddWithValue("@Ref", string.IsNullOrWhiteSpace(referenceNo) ? DBNull.Value : referenceNo.Trim());
                            cmdIns.Parameters.AddWithValue("@ReceivedBy", receivedBy ?? "system");
                            cmdIns.Parameters.AddWithValue("@Notes", string.IsNullOrWhiteSpace(notes) ? DBNull.Value : notes.Trim());
                            newPaymentId = Convert.ToInt32(cmdIns.ExecuteScalar());
                        }

                        decimal newTotalPaid = alreadyPaid + amountPaid;
                        string newStatus = newTotalPaid >= invoiceAmount
                            ? "Paid"
                            : (dueDate.Date < DateTime.Today ? "Overdue" : "Partial");

                        using (SqlCommand cmdUpd = new SqlCommand(
                            "UPDATE Invoice SET InvoiceStatus = @Status WHERE InvoiceID = @InvoiceID", con, tx))
                        {
                            cmdUpd.Parameters.AddWithValue("@Status", newStatus);
                            cmdUpd.Parameters.AddWithValue("@InvoiceID", invoiceId);
                            cmdUpd.ExecuteNonQuery();
                        }

                        tx.Commit();
                        return newPaymentId;
                    }
                    catch
                    {
                        tx.Rollback();
                        throw;
                    }
                }
            }
        }

        public DataTable GetPayments(int? invoiceId = null)
        {
            string sql = @"
                SELECT pay.PaymentID, i.InvoiceNumber, s.ShopNumber, p.FullName AS TenantName,
                       pay.PaymentDate, pay.AmountPaid, pay.PaymentMethod,
                       pay.ReferenceNo, pay.ReceivedBy, pay.Notes, pay.InvoiceID
                FROM Payment pay
                INNER JOIN Invoice i ON pay.InvoiceID = i.InvoiceID
                INNER JOIN Lease l ON i.LeaseID = l.LeaseID
                INNER JOIN Shop s ON l.ShopID = s.ShopID
                INNER JOIN Tenant t ON l.TenantID = t.TenantID
                INNER JOIN Person p ON t.TenantID = p.PersonID
                WHERE (@InvoiceID IS NULL OR pay.InvoiceID = @InvoiceID)
                ORDER BY pay.PaymentID DESC";

            return DbConnection.ExecuteQuery(sql,
                DbConnection.Param("@InvoiceID", invoiceId.HasValue ? (object)invoiceId.Value : DBNull.Value));
        }

        public DataTable GetReceiptByPaymentId(int paymentId)
        {
            string sql = @"
                SELECT pay.PaymentID, pay.PaymentDate, pay.AmountPaid, pay.PaymentMethod,
                       pay.ReferenceNo, pay.ReceivedBy, pay.Notes,
                       i.InvoiceNumber, i.InvoiceType, i.Amount AS InvoiceAmount, i.InvoiceStatus, i.Description,
                       s.ShopNumber, f.FloorName, pl.PlazaName, pl.Address AS PlazaAddress,
                       per.FullName AS TenantName, per.Phone AS TenantPhone
                FROM Payment pay
                INNER JOIN Invoice i ON pay.InvoiceID = i.InvoiceID
                INNER JOIN Lease l ON i.LeaseID = l.LeaseID
                INNER JOIN Shop s ON l.ShopID = s.ShopID
                INNER JOIN Floor f ON s.FloorID = f.FloorID
                INNER JOIN Plaza pl ON f.PlazaID = pl.PlazaID
                INNER JOIN Tenant t ON l.TenantID = t.TenantID
                INNER JOIN Person per ON t.TenantID = per.PersonID
                WHERE pay.PaymentID = @PaymentID";
            return DbConnection.ExecuteQuery(sql, DbConnection.Param("@PaymentID", paymentId));
        }
    }
}
