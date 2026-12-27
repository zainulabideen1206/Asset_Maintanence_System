namespace PlazaManagementSystem.Models
{
    // Abstract Base Class demonstrating Abstraction and Encapsulation
    public abstract class Person
    {
        private int _personId;
        private string _fullName;
        private string _phone;
        private string _email;
        private string _address;
        private string _cnic;
        private bool _isActive = true;

        public int PersonID
        {
            get { return _personId; }
            set { _personId = value; }
        }

        public string FullName
        {
            get { return _fullName; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Full name cannot be empty.");
                _fullName = value.Trim();
            }
        }

        public string Phone
        {
            get { return _phone; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Phone number cannot be empty.");
                _phone = value.Trim();
            }
        }

        public string Email
        {
            get { return _email; }
            set { _email = value == null ? "" : value.Trim(); }
        }

        public string Address
        {
            get { return _address; }
            set { _address = value == null ? "" : value.Trim(); }
        }

        public string CNIC
        {
            get { return _cnic; }
            set { _cnic = value == null ? "" : value.Trim(); }
        }

        public bool IsActive
        {
            get { return _isActive; }
            set { _isActive = value; }
        }

        // Default constructor
        protected Person() { }

        // Parameterized constructor
        protected Person(string fullName, string phone, string email, string address, string cnic)
        {
            FullName = fullName;
            Phone = phone;
            Email = email;
            Address = address;
            CNIC = cnic;
            IsActive = true;
        }

        // Abstract method overridden by derived classes (Polymorphism)
        public abstract string GetPersonType();

        // Virtual method that derived classes can override
        public virtual string GetDisplaySummary()
        {
            return $"{FullName} ({GetPersonType()}) - {Phone}";
        }

        public override string ToString()
        {
            return FullName;
        }
    }
}
