using System;

namespace CSharp_SolidPrinciples_WithOCP
{
    class PaymentProcesser
    {
        public void ProcessPayment(string paymentType)
        {
            if(paymentType == "CreaditCard")
            {
                Console.WriteLine("Processing Creaditcard Payment");
            }
            else if (paymentType == "UPI")
            {
                Console.WriteLine("Processing UPI Payment");

            }

            // in future if we need to add the below features it's if will effect the existing class "processpayment"
            // so this method is not a good method here we introduce a new method "OCP"

            //else if (paymentType == "PayPal")
            //{
            //    Console.WriteLine("Processing PayPal Payment");

            //}
            //else if (paymentType == "Debitcard")
            //{
            //    Console.WriteLine("Processing Debitcard Payment");

            //}
        }

    }
}
