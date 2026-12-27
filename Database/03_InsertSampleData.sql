-- =====================================================================
-- Plaza Management System (PMS) - UET Lahore OOP & DB Lab Project
-- Step 3 of 3: Run this file in SSMS AFTER 02_CreateTables.sql
-- Simple INSERT INTO statements only. Zero GO statements.
-- =====================================================================

USE PlazaDB;

-- 1. Plazas
INSERT INTO Plaza (PlazaName, Address, City, TotalFloors, IsActive)
VALUES
    ('Al-Rehman Commercial Plaza', 'Main Boulevard, Gulberg III', 'Lahore', 4, 1),
    ('UET Business Arcade', 'GT Road, Near University Gate 2', 'Lahore', 3, 1);

-- 2. Floors (Plaza 1 has 4 floors, Plaza 2 has 2 active floors listed)
INSERT INTO Floor (PlazaID, FloorName, FloorNumber, IsActive)
VALUES
    (1, 'Ground Floor', 0, 1),
    (1, 'First Floor', 1, 1),
    (1, 'Second Floor', 2, 1),
    (1, 'Third Floor', 3, 1),
    (2, 'Ground Floor', 0, 1),
    (2, 'First Floor', 1, 1);

-- 3. Shops (14 shops across floors)
INSERT INTO Shop (FloorID, ShopNumber, AreaSqFt, ShopCategory, ShopStatus, IsActive)
VALUES
    (1, 'G-01', 450.00, 'Pharmacy', 'Occupied', 1),
    (1, 'G-02', 600.00, 'Bank / ATM', 'Occupied', 1),
    (1, 'G-03', 380.00, 'Mobile & Tech', 'Occupied', 1),
    (1, 'G-04', 420.00, 'Cafe / Bakery', 'Vacant', 1),
    (2, 'F1-01', 500.00, 'Clothing Boutique', 'Occupied', 1),
    (2, 'F1-02', 480.00, 'Electronics', 'Occupied', 1),
    (2, 'F1-03', 350.00, 'Optics / Salon', 'Maintenance', 1),
    (2, 'F1-04', 400.00, 'Footwear', 'Vacant', 1),
    (3, 'F2-01', 650.00, 'IT Office', 'Occupied', 1),
    (3, 'F2-02', 520.00, 'Consultancy', 'Occupied', 1),
    (3, 'F2-03', 480.00, 'Travel Agency', 'Vacant', 1),
    (4, 'F3-01', 700.00, 'Training Center', 'Occupied', 1),
    (5, 'A-G01', 400.00, 'Bookshop', 'Occupied', 1),
    (6, 'A-F101', 450.00, 'Stationery & Print', 'Vacant', 1);

-- 4. Persons (Owners, Tenants, Staff, Admin Users)
-- IDs 1-3: Shop Owners
-- IDs 4-10: Tenants
-- IDs 11-16: Staff (11=Admin, 12=Accountant, 13-16=Maintenance/Support Staff)
INSERT INTO Person (FullName, Phone, Email, Address, CNIC, IsActive)
VALUES
    ('Haji Muhammad Akram', '0300-4112233', 'akram.owner@example.com', 'Model Town, Lahore', '35202-1122334-1', 1),
    ('Mrs. Samina Tariq', '0321-4455667', 'samina.owner@example.com', 'DHA Phase 5, Lahore', '35202-2233445-2', 1),
    ('Chaudhry Tariq Mahmood', '0333-9988776', 'tariq.owner@example.com', 'Johar Town, Lahore', '35202-3344556-3', 1),
    ('Kamran Siddiqui', '0301-7788991', 'kamran.pharma@example.com', 'Gulberg II, Lahore', '35201-4455667-1', 1),
    ('Bilal Ahmed', '0322-6655443', 'bilal.tech@example.com', 'Garden Town, Lahore', '35201-5566778-1', 1),
    ('Ayesha Noor', '0334-1122990', 'ayesha.boutique@example.com', 'Cavalry Ground, Lahore', '35201-6677889-2', 1),
    ('Usman Farooq', '0302-5544332', 'usman.electro@example.com', 'Faisal Town, Lahore', '35201-7788990-1', 1),
    ('Hamza Raza', '0312-8877665', 'hamza.it@example.com', 'Wapda Town, Lahore', '35201-8899001-1', 1),
    ('Sana Khalid', '0345-2233441', 'sana.consult@example.com', 'Shadman, Lahore', '35201-9900112-2', 1),
    ('Zeeshan Malik', '0300-6677112', 'zeeshan.edu@example.com', 'Allama Iqbal Town, Lahore', '35201-1011223-1', 1),
    ('Zain Ul Abideen', '0300-1234567', 'rasoolhasnat866@gmail.com', 'Gulberg III, Lahore', '35202-7700112-1', 1),
    ('Abuzar Ghaffari', '0321-2345678', 'accounts@alrehmanplaza.pk', 'Model Town, Lahore', '35202-7700113-1', 1),
    ('Hasnat Rasool', '0333-3456789', 'maintenance@alrehmanplaza.pk', 'Garden Town, Lahore', '35202-7700114-1', 1),
    ('Imran Ali', '0305-4567890', 'imran.plumber@alrehmanplaza.pk', 'Ichhra, Lahore', '35202-7700115-1', 1),
    ('Asif Mehmood', '0315-5678901', 'asif.electric@alrehmanplaza.pk', 'Samanabad, Lahore', '35202-7700116-1', 1),
    ('Rashid Hussain', '0346-6789012', 'rashid.lift@alrehmanplaza.pk', 'Township, Lahore', '35202-7700117-1', 1);

-- 5. Shop Owners
INSERT INTO ShopOwner (OwnerID, Notes)
VALUES
    (1, 'Primary owner of Ground Floor shops'),
    (2, 'Owner of First & Second Floor commercial units'),
    (3, 'Owner of Third Floor & UET Arcade units');

-- 6. Shop Ownership History
INSERT INTO ShopOwnership (ShopID, OwnerID, OwnershipStart, OwnershipEnd)
VALUES
    (1, 1, '2022-01-15', NULL),
    (2, 1, '2022-01-15', NULL),
    (3, 1, '2023-03-01', NULL),
    (4, 1, '2022-01-15', '2024-06-30'),
    (4, 2, '2024-07-01', NULL),
    (5, 2, '2022-05-10', NULL),
    (6, 2, '2022-05-10', NULL),
    (7, 2, '2023-01-01', NULL),
    (8, 2, '2023-01-01', NULL),
    (9, 2, '2022-08-01', NULL),
    (10, 2, '2022-08-01', NULL),
    (11, 3, '2023-02-01', NULL),
    (12, 3, '2022-09-01', NULL),
    (13, 3, '2023-06-01', NULL),
    (14, 3, '2023-06-01', NULL);

-- 7. Tenants
INSERT INTO Tenant (TenantID, BusinessName, Notes)
VALUES
    (4, 'CarePlus Pharmacy', '24/7 pharmacy tenant, punctual payer'),
    (5, 'Alpha Mobile Zone', 'Smartphone retail & accessories'),
    (6, 'Noor Designer Wear', 'Bridal & casual boutique'),
    (7, 'Bright Electronics', 'Home appliances showroom'),
    (8, 'NextGen Softwares', 'Software house & IT office'),
    (9, 'Horizon Consultants', 'Education & visa consultancy'),
    (10, 'Apex Skills Academy', 'IT and data science training center');

-- 8. Leases (including active, expiring soon, and one expired historical lease)
INSERT INTO Lease (ShopID, TenantID, StartDate, EndDate, MonthlyRent, SecurityDeposit, LeaseStatus, Terms)
VALUES
    (1, 4, '2025-01-01', '2027-12-31', 95000.00, 190000.00, 'Active', 'Rent due on 5th of each month; 10% annual increment.'),
    (2, 4, '2025-06-01', '2027-05-31', 120000.00, 240000.00, 'Active', 'Additional medical store & ATM space.'),
    (3, 5, '2025-02-01', '2027-01-15', 70000.00, 140000.00, 'Active', 'Expiring soon - renewal discussion pending.'),
    (5, 6, '2025-03-01', '2027-02-28', 85000.00, 170000.00, 'Active', 'Electricity meter billed separately.'),
    (6, 7, '2025-04-01', '2027-03-31', 80000.00, 160000.00, 'Active', 'Common area maintenance included.'),
    (9, 8, '2025-01-10', '2027-01-20', 110000.00, 220000.00, 'Active', 'Expiring within 30 days.'),
    (10, 9, '2025-07-01', '2027-06-30', 90000.00, 180000.00, 'Active', 'Includes 2 reserved parking slots.'),
    (12, 10, '2025-09-01', '2027-08-31', 130000.00, 260000.00, 'Active', 'Full third-floor training wing.'),
    (13, 5, '2024-01-01', '2025-01-31', 55000.00, 110000.00, 'Expired', 'Previous short-term kiosk lease.');

-- 9. Staff (linked to PersonID 11-16)
INSERT INTO Staff (PersonID, JobRole, ShiftName, HireDate, MonthlySalary, ActiveStatus)
VALUES
    (11, 'Supervisor', 'Morning', '2023-01-10', 95000.00, 1),
    (12, 'Accountant', 'Morning', '2023-03-15', 75000.00, 1),
    (13, 'Supervisor', 'Evening', '2023-05-01', 70000.00, 1),
    (14, 'Plumber', 'Morning', '2024-02-01', 42000.00, 1),
    (15, 'Electrician', 'Morning', '2024-04-10', 48000.00, 1),
    (16, 'Lift Technician', 'Evening', '2024-06-20', 55000.00, 1);

-- 10. Staff Availability (today's date dynamically set using GETDATE() cast to DATE)
INSERT INTO StaffAvailability (StaffID, WorkDate, ShiftStart, ShiftEnd, AvailabilityStatus, Notes)
VALUES
    (1, CAST(GETDATE() AS DATE), '09:00:00', '17:00:00', 'Available', 'Plaza administration on duty'),
    (2, CAST(GETDATE() AS DATE), '09:00:00', '17:00:00', 'Available', 'Accounts office open'),
    (3, CAST(GETDATE() AS DATE), '13:00:00', '21:00:00', 'Available', 'Maintenance supervisor on shift'),
    (4, CAST(GETDATE() AS DATE), '08:00:00', '16:00:00', 'Available', 'Ready for plumbing jobs'),
    (5, CAST(GETDATE() AS DATE), '08:00:00', '16:00:00', 'Busy', 'Working on First Floor DB panel'),
    (6, CAST(GETDATE() AS DATE), '12:00:00', '20:00:00', 'On Leave', 'Approved casual leave');

-- 11. Invoices (Status reflects payments below; Remaining balance is calculated dynamically)
INSERT INTO Invoice (LeaseID, InvoiceNumber, InvoiceDate, DueDate, Amount, InvoiceType, InvoiceStatus, Description)
VALUES
    (1, 'INV-2026-1001', '2026-11-01', '2026-11-10', 95000.00, 'Rent', 'Paid', 'November 2026 Shop Rent - G-01'),
    (2, 'INV-2026-1002', '2026-11-01', '2026-11-10', 120000.00, 'Rent', 'Paid', 'November 2026 Shop Rent - G-02'),
    (3, 'INV-2026-1003', '2026-11-01', '2026-11-10', 70000.00, 'Rent', 'Partial', 'November 2026 Shop Rent - G-03'),
    (4, 'INV-2026-1004', '2026-12-01', '2026-12-10', 85000.00, 'Rent', 'Paid', 'December 2026 Shop Rent - F1-01'),
    (5, 'INV-2026-1005', '2026-12-01', '2026-12-10', 80000.00, 'Rent', 'Partial', 'December 2026 Shop Rent - F1-02'),
    (6, 'INV-2026-1006', '2026-12-01', '2026-12-10', 110000.00, 'Rent', 'Overdue', 'December 2026 Shop Rent - F2-01'),
    (7, 'INV-2026-1007', '2026-12-01', '2026-12-10', 90000.00, 'Rent', 'Unpaid', 'December 2026 Shop Rent - F2-02'),
    (8, 'INV-2026-1008', '2026-12-01', '2026-12-15', 15000.00, 'Maintenance', 'Unpaid', 'Generator & Lift Service Charges - F3-01');

-- 12. Payments (Notice partial payments stored as separate rows!)
INSERT INTO Payment (InvoiceID, PaymentDate, AmountPaid, PaymentMethod, ReferenceNo, ReceivedBy, Notes)
VALUES
    (1, '2026-11-04', 95000.00, 'Bank Transfer', 'TXN-HBL-90812', 'accounts', 'Full payment received'),
    (2, '2026-11-06', 120000.00, 'Cheque', 'CHQ-441002', 'accounts', 'Cleared cheque'),
    (3, '2026-11-08', 40000.00, 'Cash', 'CASH-2026-011', 'accounts', 'First partial installment'),
    (4, '2026-12-05', 85000.00, 'Online Transfer', 'RAST-77881', 'accounts', 'Raast instant transfer'),
    (5, '2026-12-07', 50000.00, 'Cash', 'CASH-2026-024', 'accounts', 'Partial payment - balance promised');

-- 13. Maintenance Requests
INSERT INTO MaintenanceRequest (ShopID, ReportedByPersonID, Category, Priority, Description, RequestDate, RequestStatus)
VALUES
    (1, 4, 'Plumbing', 'High', 'Water leakage near back sink pipeline', DATEADD(DAY, -3, GETDATE()), 'Completed'),
    (6, 7, 'Electrical', 'Urgent', 'Main distribution breaker tripping frequently', DATEADD(DAY, -1, GETDATE()), 'In Progress'),
    (7, 6, 'HVAC', 'Medium', 'AC duct cooling issue and loud vibration', DATEADD(DAY, -2, GETDATE()), 'Assigned'),
    (9, 8, 'Lifts', 'Urgent', 'Second floor passenger lift door sensor delay', GETDATE(), 'Open'),
    (5, 6, 'Cleaning', 'Low', 'Corridor glass cleaning required outside F1-01', GETDATE(), 'Open');

-- 14. Work Assignments (assignment history preserved)
INSERT INTO WorkAssignment (RequestID, StaffID, AssignedDate, CompletionDate, WorkNotes, AssignmentStatus)
VALUES
    (1, 4, DATEADD(DAY, -3, GETDATE()), DATEADD(DAY, -2, GETDATE()), 'Replaced damaged elbow joint and tested for leaks.', 'Completed'),
    (2, 5, DATEADD(DAY, -1, GETDATE()), NULL, 'Inspecting load balance and tightening loose breaker.', 'In Progress'),
    (3, 5, DATEADD(DAY, -1, GETDATE()), NULL, 'Scheduled inspection after DB panel task.', 'Assigned');

-- 15. Complaints
INSERT INTO Complaint (PersonID, ShopID, Subject, Details, DateSubmitted, Status, ResolutionNotes)
VALUES
    (4, 1, 'Basement Parking Congestion', 'Delivery vans block the G-01 unloading ramp every morning.', DATEADD(DAY, -4, GETDATE()), 'Under Review', 'Security supervisor notified to monitor 9am-11am slot.'),
    (6, 5, 'Low Corridor Lighting', 'Two ceiling lights outside F1-01 are flickering at night.', DATEADD(DAY, -2, GETDATE()), 'Open', NULL),
    (8, 9, 'Generator Switchover Delay', 'Backup generator took 3 minutes to start during load shedding.', DATEADD(DAY, -7, GETDATE()), 'Resolved', 'Starter battery replaced and auto-transfer switch tested.');

-- 16. Roles
INSERT INTO Role (RoleName, Description)
VALUES
    ('Admin', 'Full access to Admin Panel, all plaza modules, reports, notices and user accounts'),
    ('Accounts', 'Access to User Panel with billing, invoices, payments and tenant leases'),
    ('Maintenance', 'Access to User Panel with maintenance requests, staff assignments and complaints'),
    ('User', 'Standard Tenant / Plaza User access to submit & track maintenance requests, complaints and view notices');

-- 17. User Accounts (REAL salted SHA-256 hashes - NEVER plain text!)
-- Demo credentials:
--   admin       / Admin@123     (opens Admin Panel)
--   accounts    / Accounts@123  (opens User Panel - Accounts)
--   maintenance / Maint@123     (opens User Panel - Maintenance)
--   tenant1     / Tenant@123    (opens User Panel - Tenant/User)
INSERT INTO UserAccount (PersonID, Username, PasswordHash, RoleID, IsActive)
VALUES
    (11, 'admin', 'PMS2026ADMIN01:6E3445B1FB35EEF0DAE0A4F6F27BB947E8BD29FFFD99E99DF53CB28D629B4686', 1, 1),
    (12, 'accounts', 'PMS2026ACCNT02:57F98DB307A1AA29175C782D1B0555D7011E9FF930E135894CF6F956BFEC55F5', 2, 1),
    (13, 'maintenance', 'PMS2026MAINT03:B1CF4E19AA250606C8B54D9A50DF01C513E472100EA5E48772EF2AEDC181985C', 3, 1),
    (4,  'tenant1', 'PMS2026USER004:F4E4617C1667722F45D6DF28CC6127B99716C46441F84D6E1904019DA59C9E98', 4, 1);

-- 18. Notices
INSERT INTO Notice (Title, NoticeType, NoticeText, IssueDate, ExpiryDate, PublishedByUserID, IsActive)
VALUES
    ('Scheduled Water Tank Cleaning', 'Water', 'Overhead water tanks will be cleaned this Sunday from 7:00 AM to 11:00 AM. Water supply may remain paused briefly.', CAST(GETDATE() AS DATE), DATEADD(DAY, 10, CAST(GETDATE() AS DATE)), 1, 1),
    ('Monthly Rent Due Reminder', 'General', 'Respected tenants, please clear December 2026 rent and maintenance invoices before the due date to avoid late surcharges.', CAST(GETDATE() AS DATE), DATEADD(DAY, 20, CAST(GETDATE() AS DATE)), 1, 1),
    ('Generator Maintenance Test', 'Electricity', 'Backup generator load test will be performed on Friday at 2:30 PM for 20 minutes. Please save computer work accordingly.', CAST(GETDATE() AS DATE), DATEADD(DAY, 7, CAST(GETDATE() AS DATE)), 1, 1);
