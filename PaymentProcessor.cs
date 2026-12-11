
using System;

namespace Module1_ECommercePaymentSystem
{
    abstract class PaymentProcessor
    {
        protected decimal Amount { get; set; }

        public PaymentProcessor(decimal amount)
        {
            Amount = amount;
        }

        public abstract void ProcessPayment();

        public void PrintReceipt()
        {
            Console.WriteLine("Payment Receipt");
            Console.WriteLine("Amount Paid: Rs." + Amount);
            Console.WriteLine(" ");
        }
    }
}
