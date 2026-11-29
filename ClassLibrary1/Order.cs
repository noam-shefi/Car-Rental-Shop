using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessModelCarRental
{
    // Order
    public class Order
    {
        // OrderID
        private int OrderID;
        public int MyOrderID { get { return this.OrderID; } set { this.OrderID = value; } }

        // CustomerID
        private string Username;
        public string MyUsername { get { return this.Username; } set { this.Username = value; } }

        // OrderDate
        private DateTime OrderDate;
        public DateTime MyOrderDate { get { return this.OrderDate; } set { this.OrderDate = value; } }

        // TotalPrice
        private decimal TotalPrice;
        public decimal MyTotalPrice { get { return this.TotalPrice; } set { this.TotalPrice = value; } }

        // Address
        private string Address;
        public string MyAddress { get { return this.Address; } set { this.Address = value; } }

        // AdditionalInstructions
        private string AdditionalInstructions;
        public string MyAdditionalInstructions { get { return this.AdditionalInstructions; } set { this.AdditionalInstructions = value; } }

        // Delivered
        private bool Delivered;
        public bool MyDelivered { get { return this.Delivered; } set { this.Delivered = value; } }

        public bool MyIsRental { get; set; }
        public int? MyCarID { get; set; }
        public DateTime? MyRentalStartDate { get; set; }
        public DateTime? MyRentalEndDate { get; set; }
        public string MyRentalStatus { get; set; }
        public bool MyCancellationRequested { get; set; }
        public string MyCarName { get; set; }
        public string MyPaymentStatus { get; set; }
        public string MyLastTransactionID { get; set; }
        public DateTime? MyLastPaymentDate { get; set; }
    }

    public class Payment
    {
        public int MyPaymentID { get; set; }
        public string MyTransactionID { get; set; }
        public int MyOrderID { get; set; }
        public string MyUsername { get; set; }
        public decimal MyAmount { get; set; }
        public string MyPaymentMethod { get; set; }
        public string MyPaymentStatus { get; set; }
        public DateTime MyTransactionDate { get; set; }
        public string MyTransactionReference { get; set; }
        public string MyStatusNote { get; set; }
        public DateTime? MyRefundedDate { get; set; }
        public string MyRefundedBy { get; set; }

        // Display metadata joined from User / Order / Car
        public string MyCustomerFullName { get; set; }
        public string MyCustomerEmail { get; set; }
        public string MyCarName { get; set; }
        public DateTime? MyRentalStartDate { get; set; }
        public DateTime? MyRentalEndDate { get; set; }
        public string MyRentalStatus { get; set; }
    }

    public class CheckoutContext
    {
        public Order MyOrder { get; set; }
        public Car MyCar { get; set; }
        public User MyCustomer { get; set; }
        public int MyRentalDays { get; set; }
        public decimal MyExpectedAmount { get; set; }
        public bool MyIsPaid { get; set; }
        public bool MyCanPay { get; set; }
        public string MyBlockedReason { get; set; }
        public Payment MyLatestPayment { get; set; }
        public Payment[] MyPaymentHistory { get; set; }
    }

    public class PaymentRequest
    {
        public int MyOrderID { get; set; }
        public string MyUsername { get; set; }
        public string MyPaymentMethod { get; set; }
        public string MyCardHolderName { get; set; }
        public string MyCardNumber { get; set; }
        public int? MyExpiryMonth { get; set; }
        public int? MyExpiryYear { get; set; }
        public string MySecurityCode { get; set; }
        public string MyPaymentOutcome { get; set; }
    }

    public class PaymentResult
    {
        public bool MySuccess { get; set; }
        public string MyMessage { get; set; }
        public Payment MyPayment { get; set; }
    }
}
