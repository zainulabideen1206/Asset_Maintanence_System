using System.Data;

namespace PlazaManagementSystem.Data
{
    public class ComplaintNoticeRepository
    {
        // --- COMPLAINTS ---
        public DataTable GetComplaints(string statusFilter = "All")
        {
            string sql = @"
                SELECT c.ComplaintID, s.ShopNumber, p.FullName AS SubmittedBy,
                       c.Subject, c.Details, c.DateSubmitted, c.Status, c.ResolutionNotes,
                       c.PersonID, c.ShopID
                FROM Complaint c
                INNER JOIN Person p ON c.PersonID = p.PersonID
                INNER JOIN Shop s ON c.ShopID = s.ShopID
                WHERE (@Status = 'All' OR c.Status = @Status)
                ORDER BY c.ComplaintID DESC";
            return DbConnection.ExecuteQuery(sql, DbConnection.Param("@Status", statusFilter));
        }

        public void AddComplaint(int personId, int shopId, string subject, string details)
        {
            string sql = @"
                INSERT INTO Complaint (PersonID, ShopID, Subject, Details, DateSubmitted, Status)
                VALUES (@PersonID, @ShopID, @Subject, @Details, GETDATE(), 'Open')";
            DbConnection.ExecuteNonQuery(sql,
                DbConnection.Param("@PersonID", personId),
                DbConnection.Param("@ShopID", shopId),
                DbConnection.Param("@Subject", subject.Trim()),
                DbConnection.Param("@Details", details.Trim()));
        }

        public void UpdateComplaint(int complaintId, string status, string resolutionNotes)
        {
            string sql = "UPDATE Complaint SET Status = @Status, ResolutionNotes = @Notes WHERE ComplaintID = @ID";
            DbConnection.ExecuteNonQuery(sql,
                DbConnection.Param("@Status", status),
                DbConnection.Param("@Notes", string.IsNullOrWhiteSpace(resolutionNotes) ? DBNull.Value : resolutionNotes.Trim()),
                DbConnection.Param("@ID", complaintId));
        }

        // --- NOTICES ---
        public DataTable GetNotices(bool activeOnly = false)
        {
            string sql = @"
                SELECT n.NoticeID, n.Title, n.NoticeType, n.NoticeText,
                       n.IssueDate, n.ExpiryDate, ISNULL(u.Username, 'Admin') AS PublishedBy,
                       n.IsActive
                FROM Notice n
                LEFT JOIN UserAccount u ON n.PublishedByUserID = u.UserID
                WHERE (@ActiveOnly = 0 OR (n.IsActive = 1 AND n.ExpiryDate >= CAST(GETDATE() AS DATE)))
                ORDER BY n.IssueDate DESC, n.NoticeID DESC";
            return DbConnection.ExecuteQuery(sql, DbConnection.Param("@ActiveOnly", activeOnly ? 1 : 0));
        }

        public void AddNotice(string title, string noticeType, string noticeText, DateTime issueDate, DateTime expiryDate, int? userId)
        {
            string sql = @"
                INSERT INTO Notice (Title, NoticeType, NoticeText, IssueDate, ExpiryDate, PublishedByUserID, IsActive)
                VALUES (@Title, @Type, @Text, @Issue, @Expiry, @UserID, 1)";
            DbConnection.ExecuteNonQuery(sql,
                DbConnection.Param("@Title", title.Trim()),
                DbConnection.Param("@Type", noticeType),
                DbConnection.Param("@Text", noticeText.Trim()),
                DbConnection.Param("@Issue", issueDate.Date),
                DbConnection.Param("@Expiry", expiryDate.Date),
                DbConnection.Param("@UserID", userId.HasValue ? (object)userId.Value : DBNull.Value));
        }

        public void SetNoticeActive(int noticeId, bool isActive)
        {
            DbConnection.ExecuteNonQuery(
                "UPDATE Notice SET IsActive = @Active WHERE NoticeID = @ID",
                DbConnection.Param("@Active", isActive),
                DbConnection.Param("@ID", noticeId));
        }
    }
}
