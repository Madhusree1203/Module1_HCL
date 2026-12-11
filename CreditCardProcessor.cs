
using System;

namespace Module1_ECommercePaymentSystem
{
    class CreditCardProcessor : PaymentProcessor
    {
        public CreditCardProcessor(decimal amount) : base(amount)
        {
        }
        public override void ProcessPayment()
        {
            Console.WriteLine("Credit Card Payment");
            Console.WriteLine("Validating Credit Card...");
            Console.WriteLine("Card Authorization Successful!");
            Console.WriteLine("Payment Successful!");
        }
    }
}
