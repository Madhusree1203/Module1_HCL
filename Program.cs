
using System;
using System.Collections.Generic;

namespace Module1_ECommercePaymentSystem
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("E-Commerce Payment Processing System");

            
            List<PaymentProcessor> payments = new List<PaymentProcessor>();

            
            payments.Add(new CreditCardProcessor(2500));
            payments.Add(new PayPalProcessor(1500));

            
            foreach (PaymentProcessor payment in payments)
            {
                payment.ProcessPayment();
                payment.PrintReceipt();
            }

            Console.ReadLine();
        }
    }
}
