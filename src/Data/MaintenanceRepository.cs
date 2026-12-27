using System.Data;
using Microsoft.Data.SqlClient;

namespace PlazaManagementSystem.Data
{
    public class MaintenanceRepository
    {
        public DataTable GetRequests(string statusFilter = "All", string search = "")
        {
            string sql = @"
                SELECT mr.RequestID, s.ShopNumber, f.FloorName,
                       rep.FullName AS ReportedBy, mr.Category, mr.Priority,
                       mr.Description, mr.RequestDate, mr.RequestStatus,
                       mr.ShopID, mr.ReportedByPersonID
                FROM MaintenanceRequest mr
                INNER JOIN Shop s ON mr.ShopID = s.ShopID
                INNER JOIN Floor f ON s.FloorID = f.FloorID
                INNER JOIN Person rep ON mr.ReportedByPersonID = rep.PersonID
                WHERE (@Status = 'All' OR mr.RequestStatus = @Status)
                  AND (@Search = '' OR s.ShopNumber LIKE '%' + @Search + '%' OR mr.Category LIKE '%' + @Search + '%' OR mr.Description LIKE '%' + @Search + '%')
                ORDER BY mr.RequestID DESC";

            return DbConnection.ExecuteQuery(sql,
                DbConnection.Param("@Status", statusFilter),
                DbConnection.Param("@Search", search?.Trim() ?? ""));
        }

        public void CreateRequest(int shopId, int reportedByPersonId, string category, string priority, string description)
        {
            string sql = @"
                INSERT INTO MaintenanceRequest (ShopID, ReportedByPersonID, Category, Priority, Description, RequestDate, RequestStatus)
                VALUES (@ShopID, @PersonID, @Category, @Priority, @Desc, GETDATE(), 'Open')";
            DbConnection.ExecuteNonQuery(sql,
                DbConnection.Param("@ShopID", shopId),
                DbConnection.Param("@PersonID", reportedByPersonId),
                DbConnection.Param("@Category", category),
                DbConnection.Param("@Priority", priority),
                DbConnection.Param("@Desc", description.Trim()));
        }

        public void UpdateRequestStatus(int requestId, string newStatus)
        {
            DbConnection.ExecuteNonQuery(
                "UPDATE MaintenanceRequest SET RequestStatus = @Status WHERE RequestID = @ID",
                DbConnection.Param("@Status", newStatus),
                DbConnection.Param("@ID", requestId));
        }

        // Uses transaction: marks any previous open assignment as Reassigned,
        // inserts new WorkAssignment row, and updates MaintenanceRequest status.
        public void AssignStaff(int requestId, int staffId, string workNotes)
        {
            using (SqlConnection con = DbConnection.GetConnection())
            {
                con.Open();
                using (SqlTransaction tx = con.BeginTransaction())
                {
                    try
                    {
                        using (SqlCommand cmdOld = new SqlCommand(
                            "UPDATE WorkAssignment SET AssignmentStatus = 'Reassigned' WHERE RequestID = @ReqID AND AssignmentStatus IN ('Assigned', 'In Progress')", con, tx))
                        {
                            cmdOld.Parameters.AddWithValue("@ReqID", requestId);
                            cmdOld.ExecuteNonQuery();
                        }

                        using (SqlCommand cmdIns = new SqlCommand(@"
                            INSERT INTO WorkAssignment (RequestID, StaffID, AssignedDate, WorkNotes, AssignmentStatus)
                            VALUES (@ReqID, @StaffID, GETDATE(), @Notes, 'Assigned')", con, tx))
                        {
                            cmdIns.Parameters.AddWithValue("@ReqID", requestId);
                            cmdIns.Parameters.AddWithValue("@StaffID", staffId);
                            cmdIns.Parameters.AddWithValue("@Notes", string.IsNullOrWhiteSpace(workNotes) ? DBNull.Value : workNotes.Trim());
                            cmdIns.ExecuteNonQuery();
                        }

                        using (SqlCommand cmdUpd = new SqlCommand(
                            "UPDATE MaintenanceRequest SET RequestStatus = 'Assigned' WHERE RequestID = @ReqID", con, tx))
                        {
                            cmdUpd.Parameters.AddWithValue("@ReqID", requestId);
                            cmdUpd.ExecuteNonQuery();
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

        public void UpdateAssignmentProgress(int assignmentId, int requestId, string status, string completionNotes)
        {
            using (SqlConnection con = DbConnection.GetConnection())
            {
                con.Open();
                using (SqlTransaction tx = con.BeginTransaction())
                {
                    try
                    {
                        string sqlA = status == "Completed"
                            ? "UPDATE WorkAssignment SET AssignmentStatus = @Status, CompletionDate = GETDATE(), WorkNotes = @Notes WHERE AssignmentID = @AID"
                            : "UPDATE WorkAssignment SET AssignmentStatus = @Status, WorkNotes = @Notes WHERE AssignmentID = @AID";

                        using (SqlCommand cmdA = new SqlCommand(sqlA, con, tx))
                        {
                            cmdA.Parameters.AddWithValue("@Status", status);
                            cmdA.Parameters.AddWithValue("@Notes", string.IsNullOrWhiteSpace(completionNotes) ? DBNull.Value : completionNotes.Trim());
                            cmdA.Parameters.AddWithValue("@AID", assignmentId);
                            cmdA.ExecuteNonQuery();
                        }

                        using (SqlCommand cmdR = new SqlCommand(
                            "UPDATE MaintenanceRequest SET RequestStatus = @Status WHERE RequestID = @ReqID", con, tx))
                        {
                            cmdR.Parameters.AddWithValue("@Status", status);
                            cmdR.Parameters.AddWithValue("@ReqID", requestId);
                            cmdR.ExecuteNonQuery();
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

        public DataTable GetWorkAssignments(int? requestId = null)
        {
            string sql = @"
                SELECT wa.AssignmentID, wa.RequestID, s.ShopNumber, mr.Category,
                       mr.Priority, p.FullName AS AssignedStaff, st.JobRole,
                       wa.AssignedDate, wa.CompletionDate, wa.AssignmentStatus, wa.WorkNotes
                FROM WorkAssignment wa
                INNER JOIN MaintenanceRequest mr ON wa.RequestID = mr.RequestID
                INNER JOIN Shop s ON mr.ShopID = s.ShopID
                INNER JOIN Staff st ON wa.StaffID = st.StaffID
                INNER JOIN Person p ON st.PersonID = p.PersonID
                WHERE (@ReqID IS NULL OR wa.RequestID = @ReqID)
                ORDER BY wa.AssignmentID DESC";

            return DbConnection.ExecuteQuery(sql,
                DbConnection.Param("@ReqID", requestId.HasValue ? (object)requestId.Value : DBNull.Value));
        }
    }
}
