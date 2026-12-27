using System.Data;
using Microsoft.Data.SqlClient;

namespace PlazaManagementSystem.Data
{
    public class StaffRepository
    {
        public DataTable GetStaff(string search = "")
        {
            string sql = @"
                SELECT st.StaffID, st.PersonID, p.FullName, st.JobRole, st.ShiftName,
                       p.Phone, p.Email, p.CNIC, p.Address, st.HireDate,
                       st.MonthlySalary, st.ActiveStatus
                FROM Staff st
                INNER JOIN Person p ON st.PersonID = p.PersonID
                WHERE (@Search = '' OR p.FullName LIKE '%' + @Search + '%' OR st.JobRole LIKE '%' + @Search + '%' OR p.Phone LIKE '%' + @Search + '%')
                ORDER BY st.StaffID";
            return DbConnection.ExecuteQuery(sql, DbConnection.Param("@Search", search?.Trim() ?? ""));
        }

        public DataTable GetStaffDropdown()
        {
            string sql = @"
                SELECT st.StaffID, p.FullName + ' (' + st.JobRole + ' - ' + st.ShiftName + ')' AS DisplayText
                FROM Staff st
                INNER JOIN Person p ON st.PersonID = p.PersonID
                WHERE st.ActiveStatus = 1
                ORDER BY p.FullName";
            return DbConnection.ExecuteQuery(sql);
        }

        public DataTable GetAvailableStaff(DateTime workDate)
        {
            string sql = @"
                SELECT st.StaffID,
                       p.FullName + ' - ' + st.JobRole + ' [' + ISNULL(sa.AvailabilityStatus, 'Available') + ']' AS DisplayText,
                       ISNULL(sa.AvailabilityStatus, 'Available') AS AvailabilityStatus
                FROM Staff st
                INNER JOIN Person p ON st.PersonID = p.PersonID
                LEFT JOIN StaffAvailability sa ON st.StaffID = sa.StaffID AND sa.WorkDate = @WorkDate
                WHERE st.ActiveStatus = 1
                  AND ISNULL(sa.AvailabilityStatus, 'Available') = 'Available'
                ORDER BY st.JobRole, p.FullName";
            return DbConnection.ExecuteQuery(sql, DbConnection.Param("@WorkDate", workDate.Date));
        }

        public void AddStaff(string fullName, string phone, string email, string cnic, string address,
                             string jobRole, string shiftName, DateTime hireDate, decimal salary)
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

                        using (SqlCommand cmdS = new SqlCommand(@"
                            INSERT INTO Staff (PersonID, JobRole, ShiftName, HireDate, MonthlySalary, ActiveStatus)
                            VALUES (@PersonID, @Role, @Shift, @HireDate, @Salary, 1)", con, tx))
                        {
                            cmdS.Parameters.AddWithValue("@PersonID", personId);
                            cmdS.Parameters.AddWithValue("@Role", jobRole);
                            cmdS.Parameters.AddWithValue("@Shift", shiftName);
                            cmdS.Parameters.AddWithValue("@HireDate", hireDate.Date);
                            cmdS.Parameters.AddWithValue("@Salary", salary);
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

        public void UpdateStaff(int staffId, int personId, string fullName, string phone, string email, string cnic, string address,
                                string jobRole, string shiftName, DateTime hireDate, decimal salary, bool isActive)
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
                            cmdP.Parameters.AddWithValue("@ID", personId);
                            cmdP.ExecuteNonQuery();
                        }

                        using (SqlCommand cmdS = new SqlCommand(@"
                            UPDATE Staff SET JobRole=@Role, ShiftName=@Shift, HireDate=@HireDate, MonthlySalary=@Salary, ActiveStatus=@Active
                            WHERE StaffID=@StaffID", con, tx))
                        {
                            cmdS.Parameters.AddWithValue("@Role", jobRole);
                            cmdS.Parameters.AddWithValue("@Shift", shiftName);
                            cmdS.Parameters.AddWithValue("@HireDate", hireDate.Date);
                            cmdS.Parameters.AddWithValue("@Salary", salary);
                            cmdS.Parameters.AddWithValue("@Active", isActive);
                            cmdS.Parameters.AddWithValue("@StaffID", staffId);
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

        public DataTable GetAvailability(DateTime? dateFilter = null)
        {
            string sql = @"
                SELECT sa.AvailabilityID, sa.StaffID, p.FullName AS StaffName, st.JobRole,
                       sa.WorkDate, sa.ShiftStart, sa.ShiftEnd, sa.AvailabilityStatus, sa.Notes
                FROM StaffAvailability sa
                INNER JOIN Staff st ON sa.StaffID = st.StaffID
                INNER JOIN Person p ON st.PersonID = p.PersonID
                WHERE (@WorkDate IS NULL OR sa.WorkDate = @WorkDate)
                ORDER BY sa.WorkDate DESC, p.FullName";
            return DbConnection.ExecuteQuery(sql,
                DbConnection.Param("@WorkDate", dateFilter.HasValue ? (object)dateFilter.Value.Date : DBNull.Value));
        }

        public void SaveAvailability(int staffId, DateTime workDate, TimeSpan shiftStart, TimeSpan shiftEnd, string status, string notes)
        {
            object existing = DbConnection.ExecuteScalar(
                "SELECT AvailabilityID FROM StaffAvailability WHERE StaffID = @StaffID AND WorkDate = @WorkDate",
                DbConnection.Param("@StaffID", staffId),
                DbConnection.Param("@WorkDate", workDate.Date));

            if (existing != null && existing != DBNull.Value)
            {
                DbConnection.ExecuteNonQuery(@"
                    UPDATE StaffAvailability
                    SET ShiftStart = @Start, ShiftEnd = @End, AvailabilityStatus = @Status, Notes = @Notes
                    WHERE AvailabilityID = @ID",
                    DbConnection.Param("@Start", shiftStart),
                    DbConnection.Param("@End", shiftEnd),
                    DbConnection.Param("@Status", status),
                    DbConnection.Param("@Notes", DbVal(notes)),
                    DbConnection.Param("@ID", Convert.ToInt32(existing)));
            }
            else
            {
                DbConnection.ExecuteNonQuery(@"
                    INSERT INTO StaffAvailability (StaffID, WorkDate, ShiftStart, ShiftEnd, AvailabilityStatus, Notes)
                    VALUES (@StaffID, @WorkDate, @Start, @End, @Status, @Notes)",
                    DbConnection.Param("@StaffID", staffId),
                    DbConnection.Param("@WorkDate", workDate.Date),
                    DbConnection.Param("@Start", shiftStart),
                    DbConnection.Param("@End", shiftEnd),
                    DbConnection.Param("@Status", status),
                    DbConnection.Param("@Notes", DbVal(notes)));
            }
        }

        private object DbVal(string value)
        {
            return string.IsNullOrWhiteSpace(value) ? DBNull.Value : value.Trim();
        }
    }
}
