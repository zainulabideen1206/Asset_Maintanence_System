namespace PlazaManagementSystem.Models
{
    // Derived class: Tenant inherits from Person
    public class Tenant : Person
    {
        public int TenantID
        {
            get { return PersonID; }
            set { PersonID = value; }
        }

        public string BusinessName { get; set; } = "";
        public string Notes { get; set; } = "";

        public Tenant() : base() { }

        public Tenant(string fullName, string phone, string email, string address, string cnic, string businessName)
            : base(fullName, phone, email, address, cnic)
        {
            BusinessName = businessName ?? "";
        }

        public override string GetPersonType()
        {
            return "Tenant";
        }

        public override string GetDisplaySummary()
        {
            string biz = string.IsNullOrWhiteSpace(BusinessName) ? "" : $" [{BusinessName}]";
            return $"{FullName}{biz} - {Phone}";
        }
    }

    // Derived class: ShopOwner inherits from Person
    public class ShopOwner : Person
    {
        public int OwnerID
        {
            get { return PersonID; }
            set { PersonID = value; }
        }

        public string Notes { get; set; } = "";

        public ShopOwner() : base() { }

        public ShopOwner(string fullName, string phone, string email, string address, string cnic)
            : base(fullName, phone, email, address, cnic)
        {
        }

        public override string GetPersonType()
        {
            return "Shop Owner";
        }
    }
}
