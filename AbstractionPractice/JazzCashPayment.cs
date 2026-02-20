using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AbstractionPractice
{
    internal class JazzCashPayment : Payment
    {
        public JazzCashPayment(double Amount) : base(Amount)
        {
        }

        public override void ProcessPayment()
        {
            Console.WriteLine("Processing JazzCash Payment...");
        }
    }
}
