using System.Data;
using Microsoft.Data.SqlClient;

namespace PlazaManagementSystem.Data
{
    public class PersonLeaseRepository
    {
        // --- ALL PERSONS (for reporting complaints / requests) ---
        public DataTable GetAllPersonsDropdown()
        {
            string sql = "SELECT PersonID, FullName + ' (' + Phone + ')' AS DisplayText FROM Person WHERE IsActive = 1 ORDER BY FullName";
            return DbConnection.ExecuteQuery(sql);
        }

        // --- TENANTS ---
        public DataTable GetTenants(string search = "")
        {
            string sql = @"
                SELECT t.TenantID, p.FullName, t.BusinessName, p.Phone, p.Email, p.CNIC, p.Address, t.Notes, p.IsActive
                FROM Tenant t
                INNER JOIN Person p ON t.TenantID = p.PersonID
                WHERE (@Search = '' OR p.FullName LIKE '%' + @Search + '%' OR ISNULL(t.BusinessName,'') LIKE '%' + @Search + '%' OR p.Phone LIKE '%' + @Search + '%')
                ORDER BY p.FullName";
            return DbConnection.ExecuteQuery(sql, DbConnection.Param("@Search", search?.Trim() ?? ""));
        }

        public DataTable GetTenantDropdown()
        {
            string sql = @"
                SELECT t.TenantID, p.FullName + CASE WHEN ISNULL(t.BusinessName,'') = '' THEN '' ELSE ' - ' + t.BusinessName END AS DisplayText
                FROM Tenant t
                INNER JOIN Person p ON t.TenantID = p.PersonID
                WHERE p.IsActive = 1
                ORDER BY p.FullName";
            return DbConnection.ExecuteQuery(sql);
        }

        public void AddTenant(string fullName, string phone, string email, string cnic, string address, string businessName, string notes)
        {
            using (SqlConnection con = DbConnection.GetConnection())
            {
                con.Open();
                using (SqlTransaction tx = con.BeginTransaction())
                {
                    try
                    {
                        int personId;
                        using (SqlCommand cmdP = new SqlCommand(
                            "INSERT INTO Person (FullName, Phone, Email, CNIC, Address, IsActive) OUTPUT INSERTED.PersonID VALUES (@Name, @Phone, @Email, @CNIC, @Address, 1)", con, tx))
                        {
                            cmdP.Parameters.AddWithValue("@Name", fullName.Trim());
                            cmdP.Parameters.AddWithValue("@Phone", phone.Trim());
                            cmdP.Parameters.AddWithValue("@Email", DbVal(email));
                            cmdP.Parameters.AddWithValue("@CNIC", DbVal(cnic));
                            cmdP.Parameters.AddWithValue("@Address", DbVal(address));
                            personId = Convert.ToInt32(cmdP.ExecuteScalar());
                        }

                        using (SqlCommand cmdT = new SqlCommand(
                            "INSERT INTO Tenant (TenantID, BusinessName, Notes) VALUES (@ID, @Biz, @Notes)", con, tx))
                        {
                            cmdT.Parameters.AddWithValue("@ID", personId);
                            cmdT.Parameters.AddWithValue("@Biz", DbVal(businessName));
                            cmdT.Parameters.AddWithValue("@Notes", DbVal(notes));
                            cmdT.ExecuteNonQuery();
                        }

                        tx.Commit();
                    }
                    catch
                    {
                        tx.Rollback();
                        throw;
                    }
                }
            }
        }

        public void UpdateTenant(int tenantId, string fullName, string phone, string email, string cnic, string address, string businessName, string notes, bool isActive)
        {
            using (SqlConnection con = DbConnection.GetConnection())
            {
                con.Open();
                using (SqlTransaction tx = con.BeginTransaction())
                {
                    try
                    {
                        using (SqlCommand cmdP = new SqlCommand(
                            "UPDATE Person SET FullName=@Name, Phone=@Phone, Email=@Email, CNIC=@CNIC, Address=@Address, IsActive=@Active WHERE PersonID=@ID", con, tx))
                        {
                            cmdP.Parameters.AddWithValue("@Name", fullName.Trim());
                            cmdP.Parameters.AddWithValue("@Phone", phone.Trim());
                            cmdP.Parameters.AddWithValue("@Email", DbVal(email));
                            cmdP.Parameters.AddWithValue("@CNIC", DbVal(cnic));
                            cmdP.Parameters.AddWithValue("@Address", DbVal(address));
                            cmdP.Parameters.AddWithValue("@Active", isActive);
                            cmdP.Parameters.AddWithValue("@ID", tenantId);
                            cmdP.ExecuteNonQuery();
                        }

                        using (SqlCommand cmdT = new SqlCommand(
                            "UPDATE Tenant SET BusinessName=@Biz, Notes=@Notes WHERE TenantID=@ID", con, tx))
                        {
                            cmdT.Parameters.AddWithValue("@Biz", DbVal(businessName));
                            cmdT.Parameters.AddWithValue("@Notes", DbVal(notes));
                            cmdT.Parameters.AddWithValue("@ID", tenantId);
                            cmdT.ExecuteNonQuery();
                        }

                        tx.Commit();
                    }
                    catch
                    {
                        tx.Rollback();
                        throw;
                    }
                }
            }
        }

        // --- SHOP OWNERS & OWNERSHIP HISTORY ---
        public DataTable GetOwners()
        {
            string sql = @"
                SELECT o.OwnerID, p.FullName, p.Phone, p.Email, p.CNIC, p.Address, o.Notes, p.IsActive
                FROM ShopOwner o
                INNER JOIN Person p ON o.OwnerID = p.PersonID
                ORDER BY p.FullName";
            return DbConnection.ExecuteQuery(sql);
        }

        public void AddOwner(string fullName, string phone, string email, string cnic, string address, string notes)
        {
            using (SqlConnection con = DbConnection.GetConnection())
            {
                con.Open();
                using (SqlTransaction tx = con.BeginTransaction())
                {
                    try
                    {
                        int personId;
                        using (SqlCommand cmdP = new SqlCommand(
                            "INSERT INTO Person (FullName, Phone, Email, CNIC, Address, IsActive) OUTPUT INSERTED.PersonID VALUES (@Name, @Phone, @Email, @CNIC, @Address, 1)", con, tx))
                        {
                            cmdP.Parameters.AddWithValue("@Name", fullName.Trim());
                            cmdP.Parameters.AddWithValue("@Phone", phone.Trim());
                            cmdP.Parameters.AddWithValue("@Email", DbVal(email));
                            cmdP.Parameters.AddWithValue("@CNIC", DbVal(cnic));
                            cmdP.Parameters.AddWithValue("@Address", DbVal(address));
                            personId = Convert.ToInt32(cmdP.ExecuteScalar());
                        }

                        using (SqlCommand cmdO = new SqlCommand(
                            "INSERT INTO ShopOwner (OwnerID, Notes) VALUES (@ID, @Notes)", con, tx))
                        {
                            cmdO.Parameters.AddWithValue("@ID", personId);
                            cmdO.Parameters.AddWithValue("@Notes", DbVal(notes));
                            cmdO.ExecuteNonQuery();
                        }

                        tx.Commit();
                    }
                    catch
                    {
                        tx.Rollback();
                        throw;
                    }
                }
            }
        }

        public DataTable GetOwnershipHistory()
        {
            string sql = @"
                SELECT so.OwnershipID, s.ShopNumber, f.FloorName, p.FullName AS OwnerName,
                       so.OwnershipStart, so.OwnershipEnd
                FROM ShopOwnership so
                INNER JOIN Shop s ON so.ShopID = s.ShopID
                INNER JOIN Floor f ON s.FloorID = f.FloorID
                INNER JOIN ShopOwner o ON so.OwnerID = o.OwnerID
                INNER JOIN Person p ON o.OwnerID = p.PersonID
                ORDER BY s.ShopNumber, so.OwnershipStart DESC";
            return DbConnection.ExecuteQuery(sql);
        }

        public void AddOwnership(int shopId, int ownerId, DateTime startDate, DateTime? endDate)
        {
            string sql = "INSERT INTO ShopOwnership (ShopID, OwnerID, OwnershipStart, OwnershipEnd) VALUES (@ShopID, @OwnerID, @Start, @End)";
            DbConnection.ExecuteNonQuery(sql,
                DbConnection.Param("@ShopID", shopId),
                DbConnection.Param("@OwnerID", ownerId),
                DbConnection.Param("@Start", startDate.Date),
                DbConnection.Param("@End", endDate.HasValue ? (object)endDate.Value.Date : DBNull.Value));
        }

        // --- LEASES (with Transaction to keep ShopStatus consistent) ---
        public DataTable GetLeases(string statusFilter = "All")
        {
            string sql = @"
                SELECT l.LeaseID, s.ShopNumber, f.FloorName, p.FullName AS TenantName,
                       t.BusinessName, l.StartDate, l.EndDate, l.MonthlyRent,
                       l.SecurityDeposit, l.LeaseStatus, l.Terms, l.ShopID, l.TenantID
                FROM Lease l
                INNER JOIN Shop s ON l.ShopID = s.ShopID
                INNER JOIN Floor f ON s.FloorID = f.FloorID
                INNER JOIN Tenant t ON l.TenantID = t.TenantID
                INNER JOIN Person p ON t.TenantID = p.PersonID
                WHERE (@Status = 'All' OR l.LeaseStatus = @Status)
                ORDER BY l.LeaseID DESC";
            return DbConnection.ExecuteQuery(sql, DbConnection.Param("@Status", statusFilter));
        }

        public DataTable GetActiveLeaseDropdown()
        {
            string sql = @"
                SELECT l.LeaseID,
                       s.ShopNumber + ' - ' + p.FullName + ' (Rent: Rs. ' + CONVERT(VARCHAR(20), CAST(l.MonthlyRent AS INT)) + ')' AS DisplayText,
                       l.MonthlyRent
                FROM Lease l
                INNER JOIN Shop s ON l.ShopID = s.ShopID
                INNER JOIN Tenant t ON l.TenantID = t.TenantID
                INNER JOIN Person p ON t.TenantID = p.PersonID
                WHERE l.LeaseStatus = 'Active'
                ORDER BY s.ShopNumber";
            return DbConnection.ExecuteQuery(sql);
        }

        public void CreateLease(int shopId, int tenantId, DateTime startDate, DateTime endDate, decimal monthlyRent, decimal deposit, string terms)
        {
            using (SqlConnection con = DbConnection.GetConnection())
            {
                con.Open();
                using (SqlTransaction tx = con.BeginTransaction())
                {
                    try
                    {
                        using (SqlCommand cmdL = new SqlCommand(@"
                            INSERT INTO Lease (ShopID, TenantID, StartDate, EndDate, MonthlyRent, SecurityDeposit, LeaseStatus, Terms)
                            VALUES (@ShopID, @TenantID, @Start, @End, @Rent, @Deposit, 'Active', @Terms)", con, tx))
                        {
                            cmdL.Parameters.AddWithValue("@ShopID", shopId);
                            cmdL.Parameters.AddWithValue("@TenantID", tenantId);
                            cmdL.Parameters.AddWithValue("@Start", startDate.Date);
                            cmdL.Parameters.AddWithValue("@End", endDate.Date);
                            cmdL.Parameters.AddWithValue("@Rent", monthlyRent);
                            cmdL.Parameters.AddWithValue("@Deposit", deposit);
                            cmdL.Parameters.AddWithValue("@Terms", DbVal(terms));
                            cmdL.ExecuteNonQuery();
                        }

                        // Automatically mark the shop as Occupied
                        using (SqlCommand cmdS = new SqlCommand("UPDATE Shop SET ShopStatus = 'Occupied' WHERE ShopID = @ShopID", con, tx))
                        {
                            cmdS.Parameters.AddWithValue("@ShopID", shopId);
                            cmdS.ExecuteNonQuery();
                        }

                        tx.Commit();
                    }
                    catch
                    {
                        tx.Rollback();
                        throw;
                    }
                }
            }
        }

        public void UpdateLeaseStatus(int leaseId, int shopId, string newStatus)
        {
            using (SqlConnection con = DbConnection.GetConnection())
            {
                con.Open();
                using (SqlTransaction tx = con.BeginTransaction())
                {
                    try
                    {
                        using (SqlCommand cmdL = new SqlCommand(
                            "UPDATE Lease SET LeaseStatus = @Status WHERE LeaseID = @LeaseID", con, tx))
                        {
                            cmdL.Parameters.AddWithValue("@Status", newStatus);
                            cmdL.Parameters.AddWithValue("@LeaseID", leaseId);
                            cmdL.ExecuteNonQuery();
                        }

                        if (newStatus == "Terminated" || newStatus == "Expired")
                        {
                            // Mark shop Vacant only if no other Active lease exists for this shop
                            using (SqlCommand cmdCheck = new SqlCommand(
                                "SELECT COUNT(*) FROM Lease WHERE ShopID = @ShopID AND LeaseStatus = 'Active'", con, tx))
                            {
                                cmdCheck.Parameters.AddWithValue("@ShopID", shopId);
                                int activeCount = Convert.ToInt32(cmdCheck.ExecuteScalar());
                                if (activeCount == 0)
                                {
                                    using (SqlCommand cmdS = new SqlCommand(
                                        "UPDATE Shop SET ShopStatus = 'Vacant' WHERE ShopID = @ShopID", con, tx))
                                    {
                                        cmdS.Parameters.AddWithValue("@ShopID", shopId);
                                        cmdS.ExecuteNonQuery();
                                    }
                                }
                            }
                        }

                        tx.Commit();
                    }
                    catch
                    {
                        tx.Rollback();
                        throw;
                    }
                }
            }
        }

        private object DbVal(string value)
        {
            return string.IsNullOrWhiteSpace(value) ? DBNull.Value : value.Trim();
        }
    }
}
