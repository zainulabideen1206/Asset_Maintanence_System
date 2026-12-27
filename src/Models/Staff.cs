namespace PlazaManagementSystem.Models
{
    // Derived class: Staff inherits from Person
    public class Staff : Person
    {
        private decimal _monthlySalary;

        public int StaffID { get; set; }
        public string JobRole { get; set; } = "General Staff";
        public string ShiftName { get; set; } = "Morning";
        public DateTime HireDate { get; set; } = DateTime.Today;

        public decimal MonthlySalary
        {
            get { return _monthlySalary; }
            set
            {
                if (value < 0)
                    throw new ArgumentException("Salary cannot be negative.");
                _monthlySalary = value;
            }
        }

        public Staff() : base() { }

        public Staff(string fullName, string phone, string email, string address, string cnic,
                     string jobRole, string shiftName, DateTime hireDate, decimal salary)
            : base(fullName, phone, email, address, cnic)
        {
            JobRole = jobRole;
            ShiftName = shiftName;
            HireDate = hireDate;
            MonthlySalary = salary;
        }

        public override string GetPersonType()
        {
            return "Staff";
        }

        public virtual string GetDepartment()
        {
            return "Plaza Operations";
        }

        public override string GetDisplaySummary()
        {
            return $"{FullName} - {JobRole} ({ShiftName} Shift)";
        }
    }

    // Specialized subclass: MaintenanceStaff inherits from Staff
    public class MaintenanceStaff : Staff
    {
        public string Specialty { get; set; } = "General Maintenance";

        public MaintenanceStaff() : base() { }

        public override string GetPersonType()
        {
            return "Maintenance Staff";
        }

        public override string GetDepartment()
        {
            return "Maintenance & Repairs";
        }
    }

    // Specialized subclass: AccountsStaff inherits from Staff
    public class AccountsStaff : Staff
    {
        public AccountsStaff() : base() { }

        public override string GetPersonType()
        {
            return "Accounts Staff";
        }

        public override string GetDepartment()
        {
            return "Billing & Accounts";
        }
    }
}
