-- =====================================================================
-- Plaza Management System (PMS) - Database Trigger (No GO statements)
-- In SSMS: select 'PlazaDB' in the database dropdown at the top,
-- then press F5 (Execute).
-- Automatically logs every new payment into AuditLog.
-- =====================================================================

CREATE TRIGGER trg_Payment_Audit
ON Payment
AFTER INSERT
AS
BEGIN
    INSERT INTO AuditLog (TableName, ActionType, RecordID, Details)
    SELECT
        'Payment',
        'INSERT',
        i.PaymentID,
        'Payment of Rs. ' + CONVERT(VARCHAR(30), i.AmountPaid) + ' via ' + i.PaymentMethod + ' for InvoiceID ' + CONVERT(VARCHAR(20), i.InvoiceID)
    FROM inserted i;
END;
