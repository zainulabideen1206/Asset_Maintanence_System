-- =====================================================================
-- Plaza Management System (PMS) - Useful SQL Queries for Lab / Viva
-- Simple SELECT, JOIN, GROUP BY, SUM, COUNT queries. No GO statements.
-- =====================================================================

USE PlazaDB;

-- Query 1: List all shops with their plaza, floor and occupancy status
SELECT p.PlazaName, f.FloorName, s.ShopNumber, s.AreaSqFt, s.ShopCategory, s.ShopStatus
FROM Shop s
INNER JOIN Floor f ON s.FloorID = f.FloorID
INNER JOIN Plaza p ON f.PlazaID = p.PlazaID
WHERE s.IsActive = 1
ORDER BY p.PlazaName, f.FloorNumber, s.ShopNumber;

-- Query 2: Shop Occupancy Summary (Vacant vs Occupied vs Maintenance)
SELECT ShopStatus, COUNT(*) AS TotalShops
FROM Shop
WHERE IsActive = 1
GROUP BY ShopStatus;

-- Query 3: Invoices with dynamically calculated Total Paid and Remaining Balance
SELECT
    i.InvoiceNumber,
    s.ShopNumber,
    per.FullName AS TenantName,
    i.InvoiceType,
    i.DueDate,
    i.Amount AS InvoiceAmount,
    ISNULL(SUM(pay.AmountPaid), 0) AS TotalPaid,
    i.Amount - ISNULL(SUM(pay.AmountPaid), 0) AS RemainingBalance,
    i.InvoiceStatus
FROM Invoice i
INNER JOIN Lease l ON i.LeaseID = l.LeaseID
INNER JOIN Shop s ON l.ShopID = s.ShopID
INNER JOIN Tenant t ON l.TenantID = t.TenantID
INNER JOIN Person per ON t.TenantID = per.PersonID
LEFT JOIN Payment pay ON i.InvoiceID = pay.InvoiceID
GROUP BY i.InvoiceNumber, s.ShopNumber, per.FullName, i.InvoiceType, i.DueDate, i.Amount, i.InvoiceStatus
ORDER BY i.DueDate DESC;

-- Query 4: Pending Maintenance Requests with Shop and Assigned Staff
SELECT
    mr.RequestID,
    s.ShopNumber,
    mr.Category,
    mr.Priority,
    mr.RequestStatus,
    per.FullName AS AssignedStaff,
    wa.AssignedDate
FROM MaintenanceRequest mr
INNER JOIN Shop s ON mr.ShopID = s.ShopID
LEFT JOIN WorkAssignment wa ON mr.RequestID = wa.RequestID
LEFT JOIN Staff st ON wa.StaffID = st.StaffID
LEFT JOIN Person per ON st.PersonID = per.PersonID
WHERE mr.RequestStatus IN ('Open', 'Assigned', 'In Progress')
ORDER BY mr.RequestDate DESC;

-- Query 5: Monthly Payment Collections Summary
SELECT
    YEAR(PaymentDate) AS PayYear,
    MONTH(PaymentDate) AS PayMonth,
    COUNT(*) AS PaymentCount,
    SUM(AmountPaid) AS TotalCollected
FROM Payment
GROUP BY YEAR(PaymentDate), MONTH(PaymentDate)
ORDER BY PayYear DESC, PayMonth DESC;

-- Query 6: Today's Staff Availability
SELECT per.FullName, st.JobRole, st.ShiftName, sa.WorkDate, sa.AvailabilityStatus, sa.Notes
FROM Staff st
INNER JOIN Person per ON st.PersonID = per.PersonID
LEFT JOIN StaffAvailability sa ON st.StaffID = sa.StaffID AND sa.WorkDate = CAST(GETDATE() AS DATE)
WHERE st.ActiveStatus = 1
ORDER BY st.JobRole, per.FullName;
