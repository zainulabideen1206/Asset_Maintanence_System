using System.Data;

namespace PlazaManagementSystem.Data
{
    public class PlazaRepository
    {
        // --- PLAZA ---
        public DataTable GetPlazas(string search = "")
        {
            string sql = @"
                SELECT PlazaID, PlazaName, Address, City, TotalFloors, IsActive
                FROM Plaza
                WHERE (@Search = '' OR PlazaName LIKE '%' + @Search + '%' OR City LIKE '%' + @Search + '%' OR Address LIKE '%' + @Search + '%')
                ORDER BY PlazaID";
            return DbConnection.ExecuteQuery(sql, DbConnection.Param("@Search", search?.Trim() ?? ""));
        }

        public void AddPlaza(string name, string address, string city, int totalFloors)
        {
            string sql = "INSERT INTO Plaza (PlazaName, Address, City, TotalFloors, IsActive) VALUES (@Name, @Address, @City, @Floors, 1)";
            DbConnection.ExecuteNonQuery(sql,
                DbConnection.Param("@Name", name.Trim()),
                DbConnection.Param("@Address", address.Trim()),
                DbConnection.Param("@City", city.Trim()),
                DbConnection.Param("@Floors", totalFloors));
        }

        public void UpdatePlaza(int plazaId, string name, string address, string city, int totalFloors, bool isActive)
        {
            string sql = @"
                UPDATE Plaza
                SET PlazaName = @Name, Address = @Address, City = @City, TotalFloors = @Floors, IsActive = @Active
                WHERE PlazaID = @ID";
            DbConnection.ExecuteNonQuery(sql,
                DbConnection.Param("@Name", name.Trim()),
                DbConnection.Param("@Address", address.Trim()),
                DbConnection.Param("@City", city.Trim()),
                DbConnection.Param("@Floors", totalFloors),
                DbConnection.Param("@Active", isActive),
                DbConnection.Param("@ID", plazaId));
        }

        // --- FLOORS ---
        public DataTable GetFloors(int? plazaId = null)
        {
            string sql = @"
                SELECT f.FloorID, f.PlazaID, p.PlazaName, f.FloorName, f.FloorNumber, f.IsActive
                FROM Floor f
                INNER JOIN Plaza p ON f.PlazaID = p.PlazaID
                WHERE (@PlazaID IS NULL OR f.PlazaID = @PlazaID)
                ORDER BY p.PlazaName, f.FloorNumber";
            return DbConnection.ExecuteQuery(sql, DbConnection.Param("@PlazaID", plazaId.HasValue ? (object)plazaId.Value : DBNull.Value));
        }

        public void AddFloor(int plazaId, string floorName, int floorNumber)
        {
            string sql = "INSERT INTO Floor (PlazaID, FloorName, FloorNumber, IsActive) VALUES (@PlazaID, @Name, @Num, 1)";
            DbConnection.ExecuteNonQuery(sql,
                DbConnection.Param("@PlazaID", plazaId),
                DbConnection.Param("@Name", floorName.Trim()),
                DbConnection.Param("@Num", floorNumber));
        }

        public void UpdateFloor(int floorId, int plazaId, string floorName, int floorNumber, bool isActive)
        {
            string sql = @"
                UPDATE Floor
                SET PlazaID = @PlazaID, FloorName = @Name, FloorNumber = @Num, IsActive = @Active
                WHERE FloorID = @ID";
            DbConnection.ExecuteNonQuery(sql,
                DbConnection.Param("@PlazaID", plazaId),
                DbConnection.Param("@Name", floorName.Trim()),
                DbConnection.Param("@Num", floorNumber),
                DbConnection.Param("@Active", isActive),
                DbConnection.Param("@ID", floorId));
        }

        // --- SHOPS ---
        public DataTable GetShops(string search = "", string statusFilter = "All")
        {
            string sql = @"
                SELECT s.ShopID, p.PlazaName, f.FloorName, s.ShopNumber, s.AreaSqFt,
                       s.ShopCategory, s.ShopStatus, s.IsActive, s.FloorID
                FROM Shop s
                INNER JOIN Floor f ON s.FloorID = f.FloorID
                INNER JOIN Plaza p ON f.PlazaID = p.PlazaID
                WHERE (@Search = '' OR s.ShopNumber LIKE '%' + @Search + '%' OR s.ShopCategory LIKE '%' + @Search + '%' OR f.FloorName LIKE '%' + @Search + '%' OR p.PlazaName LIKE '%' + @Search + '%')
                  AND (@Status = 'All' OR s.ShopStatus = @Status)
                ORDER BY p.PlazaName, f.FloorNumber, s.ShopNumber";
            return DbConnection.ExecuteQuery(sql,
                DbConnection.Param("@Search", search?.Trim() ?? ""),
                DbConnection.Param("@Status", statusFilter));
        }

        public DataTable GetShopDropdownList(bool vacantOnly = false)
        {
            string sql = @"
                SELECT s.ShopID,
                       s.ShopNumber + ' - ' + f.FloorName + ' (' + p.PlazaName + ') [' + s.ShopStatus + ']' AS DisplayText,
                       s.ShopStatus
                FROM Shop s
                INNER JOIN Floor f ON s.FloorID = f.FloorID
                INNER JOIN Plaza p ON f.PlazaID = p.PlazaID
                WHERE s.IsActive = 1
                  AND (@VacantOnly = 0 OR s.ShopStatus = 'Vacant')
                ORDER BY p.PlazaName, f.FloorNumber, s.ShopNumber";
            return DbConnection.ExecuteQuery(sql, DbConnection.Param("@VacantOnly", vacantOnly ? 1 : 0));
        }

        public void AddShop(int floorId, string shopNumber, decimal areaSqFt, string category, string status)
        {
            string sql = @"
                INSERT INTO Shop (FloorID, ShopNumber, AreaSqFt, ShopCategory, ShopStatus, IsActive)
                VALUES (@FloorID, @ShopNumber, @Area, @Category, @Status, 1)";
            DbConnection.ExecuteNonQuery(sql,
                DbConnection.Param("@FloorID", floorId),
                DbConnection.Param("@ShopNumber", shopNumber.Trim()),
                DbConnection.Param("@Area", areaSqFt),
                DbConnection.Param("@Category", category.Trim()),
                DbConnection.Param("@Status", status));
        }

        public void UpdateShop(int shopId, int floorId, string shopNumber, decimal areaSqFt, string category, string status, bool isActive)
        {
            string sql = @"
                UPDATE Shop
                SET FloorID = @FloorID, ShopNumber = @ShopNumber, AreaSqFt = @Area,
                    ShopCategory = @Category, ShopStatus = @Status, IsActive = @Active
                WHERE ShopID = @ID";
            DbConnection.ExecuteNonQuery(sql,
                DbConnection.Param("@FloorID", floorId),
                DbConnection.Param("@ShopNumber", shopNumber.Trim()),
                DbConnection.Param("@Area", areaSqFt),
                DbConnection.Param("@Category", category.Trim()),
                DbConnection.Param("@Status", status),
                DbConnection.Param("@Active", isActive),
                DbConnection.Param("@ID", shopId));
        }
    }
}
