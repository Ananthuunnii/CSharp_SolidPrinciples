using System;

namespace CSharp_SolidPrinciples_WithoutOCP
{

    interface IpaymentMethod
    {
        // STEP - 5
        void ProcessPayment();
    }


    class CreaditCardPayment : IpaymentMethod
    {
        public void ProcessPayment()
        {
            Console.WriteLine("Processing Creaditcard Payment");
        }
    }

    class UPIPayment : IpaymentMethod
    {
        public void ProcessPayment()
        {
            Console.WriteLine("Processing UPI Payment");
        }
    }

    class PayPalPayment : IpaymentMethod
    {
        public void ProcessPayment()
        {
            Console.WriteLine("Processing PayPal Payment");
        }
    }

    class DebitCardPayment : IpaymentMethod
    {
        public void ProcessPayment()
        {
            Console.WriteLine("Processing Debitcard Payment");
        }
    }


    class PaymentProcesser
    {
        //STEP - 3 -> this will call the ProcessPayment inside the Interface from Step 4
        public void ProcessPayment(IpaymentMethod paymentmethod)      // calling same method using interface instance
        {
            //STEP - 4 - calling the interface method
            paymentmethod.ProcessPayment();
        }
        static void Main()
        {
            //STEP - 1
            PaymentProcesser paymentprocesser = new PaymentProcesser();  // instance of the same class

            IpaymentMethod creaditcardpayment = new CreaditCardPayment();
            IpaymentMethod upipayment = new UPIPayment();
            IpaymentMethod paypalpayment = new PayPalPayment();
            IpaymentMethod debitcardpayment = new DebitCardPayment();

            while (true) {
                string paymentmethod = Console.ReadLine().ToLower();
                if(paymentmethod == "creaditcard")
                {
                    //STEP - 2  -> processPayment call the method "public void ProcessPayment(IpaymentMethod paymentmethod)"
                    paymentprocesser.ProcessPayment(creaditcardpayment);
                }else if(paymentmethod == "upi")
                {
                    paymentprocesser.ProcessPayment(upipayment);
                }else if(paymentmethod == "paypal")
                {
                    paymentprocesser.ProcessPayment(paypalpayment);
                }else if(paymentmethod == "debitcard")
                {
                    paymentprocesser.ProcessPayment(debitcardpayment);
                }
                else
                {
                    Console.WriteLine("Wrong Payment Method");
                }
            }
        
        }

    }
}
