namespace PlazaManagementSystem.Models
{
    public class Lease
    {
        public int LeaseID { get; set; }
        public int ShopID { get; set; }
        public int TenantID { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public decimal MonthlyRent { get; set; }
        public decimal SecurityDeposit { get; set; }
        public string LeaseStatus { get; set; } = "Active";
        public string Terms { get; set; } = "";
    }

    public class Invoice
    {
        public int InvoiceID { get; set; }
        public int LeaseID { get; set; }
        public string InvoiceNumber { get; set; } = "";
        public DateTime InvoiceDate { get; set; }
        public DateTime DueDate { get; set; }
        public decimal Amount { get; set; }
        public decimal TotalPaid { get; set; }
        public string InvoiceType { get; set; } = "Rent";
        public string InvoiceStatus { get; set; } = "Unpaid";
        public string Description { get; set; } = "";

        // Calculated dynamically from Invoice.Amount and SUM(Payment.AmountPaid)
        public decimal RemainingBalance
        {
            get
            {
                decimal diff = Amount - TotalPaid;
                return diff < 0 ? 0 : diff;
            }
        }
    }

    public class Payment : IPaymentRecord
    {
        public int PaymentID { get; set; }
        public int InvoiceID { get; set; }
        public DateTime PaymentDate { get; set; }
        public decimal AmountPaid { get; set; }
        public string PaymentMethod { get; set; } = "Cash";
        public string ReferenceNo { get; set; } = "";
        public string ReceivedBy { get; set; } = "";
        public string Notes { get; set; } = "";

        public string GetReceiptSummary()
        {
            PaymentMethodBase method = PaymentMethodBase.Create(PaymentMethod);
            return $"Paid Rs. {AmountPaid:N2} via {method.MethodName}. {method.GetProcessingNote(ReferenceNo)}";
        }
    }

    public class MaintenanceRequest
    {
        public int RequestID { get; set; }
        public int ShopID { get; set; }
        public int ReportedByPersonID { get; set; }
        public string Category { get; set; } = "Plumbing";
        public string Priority { get; set; } = "Medium";
        public string Description { get; set; } = "";
        public DateTime RequestDate { get; set; } = DateTime.Now;
        public string RequestStatus { get; set; } = "Open";
    }

    public class WorkAssignment
    {
        public int AssignmentID { get; set; }
        public int RequestID { get; set; }
        public int StaffID { get; set; }
        public DateTime AssignedDate { get; set; } = DateTime.Now;
        public DateTime? CompletionDate { get; set; }
        public string WorkNotes { get; set; } = "";
        public string AssignmentStatus { get; set; } = "Assigned";
    }

    public class Complaint
    {
        public int ComplaintID { get; set; }
        public int PersonID { get; set; }
        public int ShopID { get; set; }
        public string Subject { get; set; } = "";
        public string Details { get; set; } = "";
        public DateTime DateSubmitted { get; set; } = DateTime.Now;
        public string Status { get; set; } = "Open";
        public string ResolutionNotes { get; set; } = "";
    }

    public class Notice
    {
        public int NoticeID { get; set; }
        public string Title { get; set; } = "";
        public string NoticeType { get; set; } = "General";
        public string NoticeText { get; set; } = "";
        public DateTime IssueDate { get; set; } = DateTime.Today;
        public DateTime ExpiryDate { get; set; } = DateTime.Today.AddDays(7);
        public int? PublishedByUserID { get; set; }
        public bool IsActive { get; set; } = true;
    }

    public class UserAccount
    {
        public int UserID { get; set; }
        public int PersonID { get; set; }
        public string FullName { get; set; } = "";
        public string Email { get; set; } = "";
        public string Phone { get; set; } = "";
        public string Username { get; set; } = "";
        public string PasswordHash { get; set; } = "";
        public int RoleID { get; set; }
        public string RoleName { get; set; } = "";
        public bool IsActive { get; set; } = true;
        public DateTime? LastLoginAt { get; set; }

        public bool IsAdmin => RoleName.Equals("Admin", StringComparison.OrdinalIgnoreCase);
        public bool IsAccounts => RoleName.Equals("Accounts", StringComparison.OrdinalIgnoreCase);
        public bool IsMaintenance => RoleName.Equals("Maintenance", StringComparison.OrdinalIgnoreCase);
    }

    public class OtpResult
    {
        public bool Success { get; set; }
        public string Message { get; set; } = "";
        public string GeneratedOtpForDemo { get; set; } = "";
        public string DeliveryChannel { get; set; } = "";
        public string SentTo { get; set; } = "";
        public DateTime ExpiresAt { get; set; }
    }
}
