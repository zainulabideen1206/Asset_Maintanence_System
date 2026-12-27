using System.Data;

namespace PlazaManagementSystem.Data
{
    public class DashboardKpi
    {
        public int TotalShops { get; set; }
        public int OccupiedShops { get; set; }
        public int VacantShops { get; set; }
        public int MaintenanceShops { get; set; }
        public int ActiveTenants { get; set; }
        public int ExpiringLeases { get; set; }
        public decimal MonthlyCollected { get; set; }
        public decimal TotalOutstanding { get; set; }
        public int OpenRepairs { get; set; }
        public int AvailableStaffToday { get; set; }
        public int OpenComplaints { get; set; }
    }

    public class ReportRepository
    {
        public DashboardKpi GetDashboardKpis()
        {
            DashboardKpi kpi = new DashboardKpi();

            DataTable shopDt = DbConnection.ExecuteQuery(@"
                SELECT
                    COUNT(*) AS Total,
                    SUM(CASE WHEN ShopStatus = 'Occupied' THEN 1 ELSE 0 END) AS Occupied,
                    SUM(CASE WHEN ShopStatus = 'Vacant' THEN 1 ELSE 0 END) AS Vacant,
                    SUM(CASE WHEN ShopStatus = 'Maintenance' THEN 1 ELSE 0 END) AS Maint
                FROM Shop WHERE IsActive = 1");
            if (shopDt.Rows.Count > 0)
            {
                DataRow r = shopDt.Rows[0];
                kpi.TotalShops = SafeInt(r["Total"]);
                kpi.OccupiedShops = SafeInt(r["Occupied"]);
                kpi.VacantShops = SafeInt(r["Vacant"]);
                kpi.MaintenanceShops = SafeInt(r["Maint"]);
            }

            kpi.ActiveTenants = SafeInt(DbConnection.ExecuteScalar(
                "SELECT COUNT(DISTINCT TenantID) FROM Lease WHERE LeaseStatus = 'Active'"));

            kpi.ExpiringLeases = SafeInt(DbConnection.ExecuteScalar(
                "SELECT COUNT(*) FROM Lease WHERE LeaseStatus = 'Active' AND EndDate <= DATEADD(DAY, 45, CAST(GETDATE() AS DATE))"));

            kpi.MonthlyCollected = SafeDec(DbConnection.ExecuteScalar(
                "SELECT ISNULL(SUM(AmountPaid), 0) FROM Payment WHERE YEAR(PaymentDate) = YEAR(GETDATE()) AND MONTH(PaymentDate) = MONTH(GETDATE())"));

            kpi.TotalOutstanding = SafeDec(DbConnection.ExecuteScalar(@"
                SELECT ISNULL(SUM(x.Remaining), 0)
                FROM (
                    SELECT i.Amount - ISNULL(SUM(p.AmountPaid), 0) AS Remaining
                    FROM Invoice i
                    LEFT JOIN Payment p ON i.InvoiceID = p.InvoiceID
                    WHERE i.InvoiceStatus <> 'Cancelled'
                    GROUP BY i.InvoiceID, i.Amount
                ) x"));

            kpi.OpenRepairs = SafeInt(DbConnection.ExecuteScalar(
                "SELECT COUNT(*) FROM MaintenanceRequest WHERE RequestStatus IN ('Open', 'Assigned', 'In Progress')"));

            kpi.AvailableStaffToday = SafeInt(DbConnection.ExecuteScalar(@"
                SELECT COUNT(*) FROM Staff st
                LEFT JOIN StaffAvailability sa ON st.StaffID = sa.StaffID AND sa.WorkDate = CAST(GETDATE() AS DATE)
                WHERE st.ActiveStatus = 1 AND ISNULL(sa.AvailabilityStatus, 'Available') = 'Available'"));

            kpi.OpenComplaints = SafeInt(DbConnection.ExecuteScalar(
                "SELECT COUNT(*) FROM Complaint WHERE Status IN ('Open', 'Under Review')"));

            return kpi;
        }

        public DataTable GetShopOccupancyReport()
        {
            return DbConnection.ExecuteQuery(@"
                SELECT p.PlazaName, f.FloorName, s.ShopNumber, s.AreaSqFt, s.ShopCategory, s.ShopStatus,
                       ISNULL(per.FullName, '-') AS CurrentTenant,
                       ISNULL(CONVERT(VARCHAR(20), l.MonthlyRent), '-') AS MonthlyRent
                FROM Shop s
                INNER JOIN Floor f ON s.FloorID = f.FloorID
                INNER JOIN Plaza p ON f.PlazaID = p.PlazaID
                LEFT JOIN Lease l ON s.ShopID = l.ShopID AND l.LeaseStatus = 'Active'
                LEFT JOIN Tenant t ON l.TenantID = t.TenantID
                LEFT JOIN Person per ON t.TenantID = per.PersonID
                WHERE s.IsActive = 1
                ORDER BY p.PlazaName, f.FloorNumber, s.ShopNumber");
        }

        public DataTable GetVacantShopsReport()
        {
            return DbConnection.ExecuteQuery(@"
                SELECT p.PlazaName, f.FloorName, s.ShopNumber, s.AreaSqFt, s.ShopCategory, s.ShopStatus
                FROM Shop s
                INNER JOIN Floor f ON s.FloorID = f.FloorID
                INNER JOIN Plaza p ON f.PlazaID = p.PlazaID
                WHERE s.IsActive = 1 AND s.ShopStatus = 'Vacant'
                ORDER BY p.PlazaName, f.FloorNumber, s.ShopNumber");
        }

        public DataTable GetLeaseExpiryReport(int withinDays = 60)
        {
            return DbConnection.ExecuteQuery(@"
                SELECT s.ShopNumber, f.FloorName, p.FullName AS TenantName, p.Phone,
                       l.StartDate, l.EndDate,
                       DATEDIFF(DAY, CAST(GETDATE() AS DATE), l.EndDate) AS DaysRemaining,
                       l.MonthlyRent, l.LeaseStatus
                FROM Lease l
                INNER JOIN Shop s ON l.ShopID = s.ShopID
                INNER JOIN Floor f ON s.FloorID = f.FloorID
                INNER JOIN Tenant t ON l.TenantID = t.TenantID
                INNER JOIN Person p ON t.TenantID = p.PersonID
                WHERE l.LeaseStatus = 'Active' AND l.EndDate <= DATEADD(DAY, @Days, CAST(GETDATE() AS DATE))
                ORDER BY l.EndDate ASC",
                DbConnection.Param("@Days", withinDays));
        }

        public DataTable GetMonthlyCollectionsReport()
        {
            return DbConnection.ExecuteQuery(@"
                SELECT YEAR(PaymentDate) AS PayYear,
                       MONTH(PaymentDate) AS PayMonth,
                       DATENAME(MONTH, PaymentDate) AS MonthName,
                       COUNT(*) AS PaymentCount,
                       SUM(AmountPaid) AS TotalCollected
                FROM Payment
                GROUP BY YEAR(PaymentDate), MONTH(PaymentDate), DATENAME(MONTH, PaymentDate)
                ORDER BY PayYear DESC, PayMonth DESC");
        }

        public DataTable GetUnpaidInvoicesReport()
        {
            return DbConnection.ExecuteQuery(@"
                SELECT i.InvoiceNumber, s.ShopNumber, p.FullName AS TenantName, p.Phone,
                       i.InvoiceType, i.DueDate, i.Amount AS InvoiceAmount,
                       ISNULL(SUM(pay.AmountPaid), 0) AS TotalPaid,
                       i.Amount - ISNULL(SUM(pay.AmountPaid), 0) AS RemainingBalance,
                       i.InvoiceStatus
                FROM Invoice i
                INNER JOIN Lease l ON i.LeaseID = l.LeaseID
                INNER JOIN Shop s ON l.ShopID = s.ShopID
                INNER JOIN Tenant t ON l.TenantID = t.TenantID
                INNER JOIN Person p ON t.TenantID = p.PersonID
                LEFT JOIN Payment pay ON i.InvoiceID = pay.InvoiceID
                WHERE i.InvoiceStatus IN ('Unpaid', 'Partial', 'Overdue')
                GROUP BY i.InvoiceNumber, s.ShopNumber, p.FullName, p.Phone,
                         i.InvoiceType, i.DueDate, i.Amount, i.InvoiceStatus
                ORDER BY i.DueDate ASC");
        }

        public DataTable GetStaffDutyReport()
        {
            return DbConnection.ExecuteQuery(@"
                SELECT p.FullName AS StaffName, st.JobRole, st.ShiftName, p.Phone,
                       CAST(GETDATE() AS DATE) AS WorkDate,
                       ISNULL(sa.AvailabilityStatus, 'Available') AS DutyStatus,
                       ISNULL(sa.Notes, '-') AS Notes
                FROM Staff st
                INNER JOIN Person p ON st.PersonID = p.PersonID
                LEFT JOIN StaffAvailability sa ON st.StaffID = sa.StaffID AND sa.WorkDate = CAST(GETDATE() AS DATE)
                WHERE st.ActiveStatus = 1
                ORDER BY st.JobRole, p.FullName");
        }

        public DataTable GetPendingMaintenanceReport()
        {
            return DbConnection.ExecuteQuery(@"
                SELECT mr.RequestID, s.ShopNumber, mr.Category, mr.Priority, mr.RequestStatus,
                       mr.RequestDate, mr.Description,
                       ISNULL(p.FullName, 'Unassigned') AS AssignedStaff
                FROM MaintenanceRequest mr
                INNER JOIN Shop s ON mr.ShopID = s.ShopID
                LEFT JOIN WorkAssignment wa ON mr.RequestID = wa.RequestID AND wa.AssignmentStatus IN ('Assigned', 'In Progress')
                LEFT JOIN Staff st ON wa.StaffID = st.StaffID
                LEFT JOIN Person p ON st.PersonID = p.PersonID
                WHERE mr.RequestStatus IN ('Open', 'Assigned', 'In Progress')
                ORDER BY CASE mr.Priority WHEN 'Urgent' THEN 1 WHEN 'High' THEN 2 WHEN 'Medium' THEN 3 ELSE 4 END, mr.RequestDate ASC");
        }

        private int SafeInt(object val) => (val == null || val == DBNull.Value) ? 0 : Convert.ToInt32(val);
        private decimal SafeDec(object val) => (val == null || val == DBNull.Value) ? 0m : Convert.ToDecimal(val);
    }
}
