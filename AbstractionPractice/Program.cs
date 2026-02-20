using AbstractionPractice;

Payment CCpyment = new CreditCardPayment(5000);
CCpyment.ValidatePayment();
CCpyment.ProcessPayment();
CCpyment.GenerateReceipt();

Console.WriteLine("----------------");

Payment JCpyment = new JazzCashPayment(2000);
JCpyment.ValidatePayment();
JCpyment.ProcessPayment();
JCpyment.GenerateReceipt();