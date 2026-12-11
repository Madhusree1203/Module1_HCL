
using System;

namespace Module1_ECommercePaymentSystem
{
    class PayPalProcessor : PaymentProcessor
    {
        public PayPalProcessor(decimal amount) : base(amount)
        {
        }

        public override void ProcessPayment()
        {
            Console.WriteLine("PayPal Payment");
            Console.WriteLine("Checking PayPal Login...");
            Console.WriteLine("PayPal Login Successful!");
            Console.WriteLine("Payment Successful!");
        }
    }
}
