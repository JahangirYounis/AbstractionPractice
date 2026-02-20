using System;
namespace AbstractionPractice
{
    abstract class Payment
    {
        protected double amount;

        public Payment(double Amount)
        {
            amount = Amount;
        }

        // Abstract method (it must be implemented in child class, without  it program will not  work)
        public abstract void ProcessPayment();

        // Normal method (common Method wich we used in any class)
        public void GenerateReceipt()
        {
            Console.WriteLine("Receipt Generated for Rs: " + amount);
        }

        public void ValidatePayment()
        {
            Console.WriteLine("Payment Validated...");
        }
    }
}
