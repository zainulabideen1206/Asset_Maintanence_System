namespace PlazaManagementSystem.Models
{
    // Interface demonstrating Abstraction & Polymorphism (from Proposal Page 4)
    public interface IPaymentRecord
    {
        string GetReceiptSummary();
        string PaymentMethod { get; }
        decimal AmountPaid { get; }
    }

    // Abstract PaymentMethod class for polymorphic payment handling
    public abstract class PaymentMethodBase
    {
        public abstract string MethodName { get; }
        public abstract bool RequiresReferenceNumber { get; }
        public abstract string GetProcessingNote(string referenceNo);

        // Factory helper returning the correct concrete subclass
        public static PaymentMethodBase Create(string methodName)
        {
            switch (methodName)
            {
                case "Bank Transfer": return new BankTransferPayment();
                case "Cheque": return new ChequePayment();
                case "Online Transfer": return new OnlineTransferPayment();
                default: return new CashPayment();
            }
        }
    }

    public class CashPayment : PaymentMethodBase
    {
        public override string MethodName => "Cash";
        public override bool RequiresReferenceNumber => false;
        public override string GetProcessingNote(string referenceNo)
            => "Cash received at Plaza Accounts Counter.";
    }

    public class BankTransferPayment : PaymentMethodBase
    {
        public override string MethodName => "Bank Transfer";
        public override bool RequiresReferenceNumber => true;
        public override string GetProcessingNote(string referenceNo)
            => $"Bank transfer verified via Ref: {referenceNo}";
    }

    public class ChequePayment : PaymentMethodBase
    {
        public override string MethodName => "Cheque";
        public override bool RequiresReferenceNumber => true;
        public override string GetProcessingNote(string referenceNo)
            => $"Cheque No. {referenceNo} recorded for clearing.";
    }

    public class OnlineTransferPayment : PaymentMethodBase
    {
        public override string MethodName => "Online Transfer";
        public override bool RequiresReferenceNumber => true;
        public override string GetProcessingNote(string referenceNo)
            => $"Online / Raast transfer Ref: {referenceNo}";
    }
}
