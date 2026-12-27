-- =====================================================================
-- Plaza Management System (PMS) - UET Lahore OOP & DB Lab Project
-- Step 2 of 3: Run this file in SSMS AFTER running 01_CreateDatabase.sql
-- Simple SQL syntax: standard CREATE TABLE, PK, FK, UNIQUE, CHECK.
-- No GO statements, no triggers, no cursors, no complicated syntax.
-- =====================================================================

USE PlazaDB;

-- 1. Plaza table (stores commercial plaza details)
CREATE TABLE Plaza (
    PlazaID INT IDENTITY(1,1) PRIMARY KEY,
    PlazaName NVARCHAR(120) NOT NULL,
    Address NVARCHAR(250) NOT NULL,
    City NVARCHAR(80) NOT NULL DEFAULT 'Lahore',
    TotalFloors INT NOT NULL CHECK (TotalFloors >= 1),
    IsActive BIT NOT NULL DEFAULT 1
);

-- 2. Floor table (Plaza contains Floors - Composition)
CREATE TABLE Floor (
    FloorID INT IDENTITY(1,1) PRIMARY KEY,
    PlazaID INT NOT NULL,
    FloorName NVARCHAR(60) NOT NULL,
    FloorNumber INT NOT NULL,
    IsActive BIT NOT NULL DEFAULT 1,
    CONSTRAINT FK_Floor_Plaza FOREIGN KEY (PlazaID) REFERENCES Plaza(PlazaID),
    CONSTRAINT UQ_Floor_PlazaNumber UNIQUE (PlazaID, FloorNumber)
);

-- 3. Shop table (Floor contains Shops - Composition)
CREATE TABLE Shop (
    ShopID INT IDENTITY(1,1) PRIMARY KEY,
    FloorID INT NOT NULL,
    ShopNumber NVARCHAR(30) NOT NULL,
    AreaSqFt DECIMAL(10,2) NOT NULL CHECK (AreaSqFt > 0),
    ShopCategory NVARCHAR(60) NOT NULL,
    ShopStatus NVARCHAR(20) NOT NULL DEFAULT 'Vacant',
    IsActive BIT NOT NULL DEFAULT 1,
    CONSTRAINT FK_Shop_Floor FOREIGN KEY (FloorID) REFERENCES Floor(FloorID),
    CONSTRAINT UQ_Shop_FloorNumber UNIQUE (FloorID, ShopNumber),
    CONSTRAINT CK_Shop_Status CHECK (ShopStatus IN ('Vacant', 'Occupied', 'Maintenance'))
);

-- 4. Person table (Base entity for Tenant, ShopOwner, Staff, Users)
CREATE TABLE Person (
    PersonID INT IDENTITY(1,1) PRIMARY KEY,
    FullName NVARCHAR(120) NOT NULL,
    Phone NVARCHAR(30) NOT NULL,
    Email NVARCHAR(120) NULL,
    Address NVARCHAR(250) NULL,
    CNIC NVARCHAR(25) NULL,
    IsActive BIT NOT NULL DEFAULT 1
);

-- 5. Tenant table (inherits Person using shared PK/FK)
CREATE TABLE Tenant (
    TenantID INT PRIMARY KEY,
    BusinessName NVARCHAR(120) NULL,
    Notes NVARCHAR(300) NULL,
    CONSTRAINT FK_Tenant_Person FOREIGN KEY (TenantID) REFERENCES Person(PersonID)
);

-- 6. ShopOwner table (inherits Person using shared PK/FK)
CREATE TABLE ShopOwner (
    OwnerID INT PRIMARY KEY,
    Notes NVARCHAR(300) NULL,
    CONSTRAINT FK_ShopOwner_Person FOREIGN KEY (OwnerID) REFERENCES Person(PersonID)
);

-- 7. ShopOwnership table (keeps ownership history for every shop)
CREATE TABLE ShopOwnership (
    OwnershipID INT IDENTITY(1,1) PRIMARY KEY,
    ShopID INT NOT NULL,
    OwnerID INT NOT NULL,
    OwnershipStart DATE NOT NULL,
    OwnershipEnd DATE NULL,
    CONSTRAINT FK_ShopOwnership_Shop FOREIGN KEY (ShopID) REFERENCES Shop(ShopID),
    CONSTRAINT FK_ShopOwnership_Owner FOREIGN KEY (OwnerID) REFERENCES ShopOwner(OwnerID),
    CONSTRAINT CK_ShopOwnership_Dates CHECK (OwnershipEnd IS NULL OR OwnershipEnd >= OwnershipStart)
);

-- 8. Lease table (connects a Shop with a Tenant over time)
CREATE TABLE Lease (
    LeaseID INT IDENTITY(1,1) PRIMARY KEY,
    ShopID INT NOT NULL,
    TenantID INT NOT NULL,
    StartDate DATE NOT NULL,
    EndDate DATE NOT NULL,
    MonthlyRent DECIMAL(12,2) NOT NULL CHECK (MonthlyRent > 0),
    SecurityDeposit DECIMAL(12,2) NOT NULL DEFAULT 0 CHECK (SecurityDeposit >= 0),
    LeaseStatus NVARCHAR(20) NOT NULL DEFAULT 'Active',
    Terms NVARCHAR(400) NULL,
    CONSTRAINT FK_Lease_Shop FOREIGN KEY (ShopID) REFERENCES Shop(ShopID),
    CONSTRAINT FK_Lease_Tenant FOREIGN KEY (TenantID) REFERENCES Tenant(TenantID),
    CONSTRAINT CK_Lease_Dates CHECK (EndDate >= StartDate),
    CONSTRAINT CK_Lease_Status CHECK (LeaseStatus IN ('Active', 'Expired', 'Terminated'))
);

-- 9. Staff table (stores employees linked to Person)
CREATE TABLE Staff (
    StaffID INT IDENTITY(1,1) PRIMARY KEY,
    PersonID INT NOT NULL UNIQUE,
    JobRole NVARCHAR(60) NOT NULL,
    ShiftName NVARCHAR(40) NOT NULL DEFAULT 'Morning',
    HireDate DATE NOT NULL,
    MonthlySalary DECIMAL(12,2) NOT NULL DEFAULT 0 CHECK (MonthlySalary >= 0),
    ActiveStatus BIT NOT NULL DEFAULT 1,
    CONSTRAINT FK_Staff_Person FOREIGN KEY (PersonID) REFERENCES Person(PersonID)
);

-- 10. StaffAvailability table (date-wise shifts, availability and attendance)
CREATE TABLE StaffAvailability (
    AvailabilityID INT IDENTITY(1,1) PRIMARY KEY,
    StaffID INT NOT NULL,
    WorkDate DATE NOT NULL,
    ShiftStart TIME NOT NULL,
    ShiftEnd TIME NOT NULL,
    AvailabilityStatus NVARCHAR(20) NOT NULL DEFAULT 'Available',
    Notes NVARCHAR(200) NULL,
    CONSTRAINT FK_StaffAvail_Staff FOREIGN KEY (StaffID) REFERENCES Staff(StaffID),
    CONSTRAINT UQ_StaffAvail_Date UNIQUE (StaffID, WorkDate),
    CONSTRAINT CK_StaffAvail_Status CHECK (AvailabilityStatus IN ('Available', 'Busy', 'On Leave', 'Absent'))
);

-- 11. Invoice table (balances are calculated from Payment rows, not duplicated)
CREATE TABLE Invoice (
    InvoiceID INT IDENTITY(1,1) PRIMARY KEY,
    LeaseID INT NOT NULL,
    InvoiceNumber NVARCHAR(40) NOT NULL UNIQUE,
    InvoiceDate DATE NOT NULL,
    DueDate DATE NOT NULL,
    Amount DECIMAL(12,2) NOT NULL CHECK (Amount > 0),
    InvoiceType NVARCHAR(30) NOT NULL,
    InvoiceStatus NVARCHAR(20) NOT NULL DEFAULT 'Unpaid',
    Description NVARCHAR(300) NULL,
    CONSTRAINT FK_Invoice_Lease FOREIGN KEY (LeaseID) REFERENCES Lease(LeaseID),
    CONSTRAINT CK_Invoice_Dates CHECK (DueDate >= InvoiceDate),
    CONSTRAINT CK_Invoice_Type CHECK (InvoiceType IN ('Rent', 'Maintenance', 'Utility', 'Service', 'Other')),
    CONSTRAINT CK_Invoice_Status CHECK (InvoiceStatus IN ('Unpaid', 'Partial', 'Paid', 'Overdue', 'Cancelled'))
);

-- 12. Payment table (each full or partial payment is its own row)
CREATE TABLE Payment (
    PaymentID INT IDENTITY(1,1) PRIMARY KEY,
    InvoiceID INT NOT NULL,
    PaymentDate DATE NOT NULL,
    AmountPaid DECIMAL(12,2) NOT NULL CHECK (AmountPaid > 0),
    PaymentMethod NVARCHAR(30) NOT NULL,
    ReferenceNo NVARCHAR(60) NULL,
    ReceivedBy NVARCHAR(80) NULL,
    Notes NVARCHAR(250) NULL,
    CONSTRAINT FK_Payment_Invoice FOREIGN KEY (InvoiceID) REFERENCES Invoice(InvoiceID),
    CONSTRAINT CK_Payment_Method CHECK (PaymentMethod IN ('Cash', 'Bank Transfer', 'Cheque', 'Online Transfer'))
);

-- 13. MaintenanceRequest table (repair requests for shops/facilities)
CREATE TABLE MaintenanceRequest (
    RequestID INT IDENTITY(1,1) PRIMARY KEY,
    ShopID INT NOT NULL,
    ReportedByPersonID INT NOT NULL,
    Category NVARCHAR(40) NOT NULL,
    Priority NVARCHAR(20) NOT NULL DEFAULT 'Medium',
    Description NVARCHAR(500) NOT NULL,
    RequestDate DATETIME NOT NULL DEFAULT GETDATE(),
    RequestStatus NVARCHAR(25) NOT NULL DEFAULT 'Open',
    CONSTRAINT FK_MaintReq_Shop FOREIGN KEY (ShopID) REFERENCES Shop(ShopID),
    CONSTRAINT FK_MaintReq_Person FOREIGN KEY (ReportedByPersonID) REFERENCES Person(PersonID),
    CONSTRAINT CK_MaintReq_Category CHECK (Category IN ('Plumbing', 'Electrical', 'Lifts', 'Cleaning', 'HVAC', 'Security', 'Other')),
    CONSTRAINT CK_MaintReq_Priority CHECK (Priority IN ('Low', 'Medium', 'High', 'Urgent')),
    CONSTRAINT CK_MaintReq_Status CHECK (RequestStatus IN ('Open', 'Assigned', 'In Progress', 'Completed', 'Cancelled'))
);

-- 14. WorkAssignment table (separate table keeps full assignment history)
CREATE TABLE WorkAssignment (
    AssignmentID INT IDENTITY(1,1) PRIMARY KEY,
    RequestID INT NOT NULL,
    StaffID INT NOT NULL,
    AssignedDate DATETIME NOT NULL DEFAULT GETDATE(),
    CompletionDate DATETIME NULL,
    WorkNotes NVARCHAR(400) NULL,
    AssignmentStatus NVARCHAR(20) NOT NULL DEFAULT 'Assigned',
    CONSTRAINT FK_WorkAssign_Request FOREIGN KEY (RequestID) REFERENCES MaintenanceRequest(RequestID),
    CONSTRAINT FK_WorkAssign_Staff FOREIGN KEY (StaffID) REFERENCES Staff(StaffID),
    CONSTRAINT CK_WorkAssign_Status CHECK (AssignmentStatus IN ('Assigned', 'In Progress', 'Completed', 'Reassigned'))
);

-- 15. Complaint table (tenant/owner complaints tracking)
CREATE TABLE Complaint (
    ComplaintID INT IDENTITY(1,1) PRIMARY KEY,
    PersonID INT NOT NULL,
    ShopID INT NOT NULL,
    Subject NVARCHAR(120) NOT NULL,
    Details NVARCHAR(600) NOT NULL,
    DateSubmitted DATETIME NOT NULL DEFAULT GETDATE(),
    Status NVARCHAR(25) NOT NULL DEFAULT 'Open',
    ResolutionNotes NVARCHAR(400) NULL,
    CONSTRAINT FK_Complaint_Person FOREIGN KEY (PersonID) REFERENCES Person(PersonID),
    CONSTRAINT FK_Complaint_Shop FOREIGN KEY (ShopID) REFERENCES Shop(ShopID),
    CONSTRAINT CK_Complaint_Status CHECK (Status IN ('Open', 'Under Review', 'Resolved'))
);

-- 16. Role table (Admin, Accounts, Maintenance)
CREATE TABLE Role (
    RoleID INT IDENTITY(1,1) PRIMARY KEY,
    RoleName NVARCHAR(40) NOT NULL UNIQUE,
    Description NVARCHAR(200) NULL
);

-- 17. UserAccount table (salted SHA-256 PasswordHash, never plain text)
CREATE TABLE UserAccount (
    UserID INT IDENTITY(1,1) PRIMARY KEY,
    PersonID INT NOT NULL,
    Username NVARCHAR(50) NOT NULL UNIQUE,
    PasswordHash NVARCHAR(200) NOT NULL,
    RoleID INT NOT NULL,
    IsActive BIT NOT NULL DEFAULT 1,
    CreatedAt DATETIME NOT NULL DEFAULT GETDATE(),
    LastLoginAt DATETIME NULL,
    CONSTRAINT FK_User_Person FOREIGN KEY (PersonID) REFERENCES Person(PersonID),
    CONSTRAINT FK_User_Role FOREIGN KEY (RoleID) REFERENCES Role(RoleID)
);

-- 18. Notice table (public plaza notices with expiry date)
CREATE TABLE Notice (
    NoticeID INT IDENTITY(1,1) PRIMARY KEY,
    Title NVARCHAR(140) NOT NULL,
    NoticeType NVARCHAR(40) NOT NULL DEFAULT 'General',
    NoticeText NVARCHAR(800) NOT NULL,
    IssueDate DATE NOT NULL,
    ExpiryDate DATE NOT NULL,
    PublishedByUserID INT NULL,
    IsActive BIT NOT NULL DEFAULT 1,
    CONSTRAINT FK_Notice_User FOREIGN KEY (PublishedByUserID) REFERENCES UserAccount(UserID),
    CONSTRAINT CK_Notice_Dates CHECK (ExpiryDate >= IssueDate),
    CONSTRAINT CK_Notice_Type CHECK (NoticeType IN ('General', 'Maintenance', 'Safety', 'Water', 'Electricity'))
);

-- 19. OtpVerification table (6-digit OTP for login 2FA and password reset)
CREATE TABLE OtpVerification (
    OtpID INT IDENTITY(1,1) PRIMARY KEY,
    UserID INT NOT NULL,
    OtpCode NVARCHAR(10) NOT NULL,
    Purpose NVARCHAR(30) NOT NULL,
    DeliveryChannel NVARCHAR(30) NOT NULL DEFAULT 'Demo/Email',
    SentTo NVARCHAR(120) NULL,
    CreatedAt DATETIME NOT NULL DEFAULT GETDATE(),
    ExpiresAt DATETIME NOT NULL,
    AttemptCount INT NOT NULL DEFAULT 0 CHECK (AttemptCount >= 0),
    IsUsed BIT NOT NULL DEFAULT 0,
    CONSTRAINT FK_Otp_User FOREIGN KEY (UserID) REFERENCES UserAccount(UserID),
    CONSTRAINT CK_Otp_Purpose CHECK (Purpose IN ('Login', 'PasswordReset'))
);

-- 20. AuditLog table (automatically populated by database trigger)
CREATE TABLE AuditLog (
    AuditID INT IDENTITY(1,1) PRIMARY KEY,
    TableName NVARCHAR(60) NOT NULL,
    ActionType NVARCHAR(20) NOT NULL,
    RecordID INT NOT NULL,
    Details NVARCHAR(300) NOT NULL,
    ActionDate DATETIME NOT NULL DEFAULT GETDATE()
);

-- 21. SystemSettings table (stores Email OTP SMTP configuration)
CREATE TABLE SystemSettings (
    SettingKey NVARCHAR(60) PRIMARY KEY,
    SettingValue NVARCHAR(300) NOT NULL
);
