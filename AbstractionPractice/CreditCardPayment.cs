using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AbstractionPractice
{
    internal class CreditCardPayment : Payment
    {
        public CreditCardPayment(double amount) : base(amount) 
        { 
        }

        public override void ProcessPayment()
        {
            Console.WriteLine("Processing Credit Card Payment...");
        }
    }
}
