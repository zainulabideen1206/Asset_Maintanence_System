namespace PlazaManagementSystem.Models
{
    // Composition: Plaza contains Floors, and each Floor contains Shops.
    public class Plaza
    {
        public int PlazaID { get; set; }
        public string PlazaName { get; set; } = "";
        public string Address { get; set; } = "";
        public string City { get; set; } = "Lahore";
        public int TotalFloors { get; set; } = 1;
        public bool IsActive { get; set; } = true;

        // Composition relationship: Plaza owns a list of Floors
        public List<Floor> Floors { get; set; } = new List<Floor>();

        public Plaza() { }

        public Plaza(string name, string address, string city, int totalFloors)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new ArgumentException("Plaza name is required.");
            if (totalFloors < 1)
                throw new ArgumentException("Total floors must be at least 1.");

            PlazaName = name.Trim();
            Address = address?.Trim() ?? "";
            City = string.IsNullOrWhiteSpace(city) ? "Lahore" : city.Trim();
            TotalFloors = totalFloors;
            IsActive = true;
        }

        public override string ToString()
        {
            return PlazaName;
        }
    }

    public class Floor
    {
        public int FloorID { get; set; }
        public int PlazaID { get; set; }
        public string PlazaName { get; set; } = "";
        public string FloorName { get; set; } = "";
        public int FloorNumber { get; set; }
        public bool IsActive { get; set; } = true;

        // Composition relationship: Floor owns a list of Shops
        public List<Shop> Shops { get; set; } = new List<Shop>();

        public override string ToString()
        {
            return string.IsNullOrEmpty(PlazaName) ? FloorName : $"{PlazaName} - {FloorName}";
        }
    }

    public class Shop
    {
        private decimal _areaSqFt;

        public int ShopID { get; set; }
        public int FloorID { get; set; }
        public string ShopNumber { get; set; } = "";
        public string FloorName { get; set; } = "";
        public string PlazaName { get; set; } = "";

        public decimal AreaSqFt
        {
            get { return _areaSqFt; }
            set
            {
                if (value <= 0)
                    throw new ArgumentException("Shop area must be greater than zero.");
                _areaSqFt = value;
            }
        }

        public string ShopCategory { get; set; } = "Retail";
        public string ShopStatus { get; set; } = "Vacant";
        public bool IsActive { get; set; } = true;

        public override string ToString()
        {
            return $"{ShopNumber} ({FloorName})";
        }
    }
}
