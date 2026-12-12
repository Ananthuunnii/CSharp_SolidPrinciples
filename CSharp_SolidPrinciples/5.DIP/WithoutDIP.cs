using System;
namespace CSharp_SolidPrinciples._5.withoutDPI
{


    //Low level class
    class KitchenService
    {
        public void PrepareFood(string order)
        {
            Console.WriteLine($"Prepare {order} in the Main kitchen. this is used for morning orders.");
        }
    }
    //Low level class
    class ExternalKitchenService
    {
        public void PrepareFood(string order)
        {
            Console.WriteLine($"Prepare {order} in the External kitchen. this is handles for Night-Time orders.");
        }
    }

    //high level class

    //this get conflict while we have multiple orders and the order need 
    // we calling orders in preparefood  we can't superate the night and morning orders
    class OrderHandler
    {
        private KitchenService kitchen = new KitchenService();

        public void Takeorder(string order)
        {
            Console.WriteLine($"Server Taking Order:{order}");
            kitchen.PrepareFood(order);

        }
        public void TakeorderNight(string order)
        {
            Console.WriteLine($"Server Taking Order at night :{order}");
            kitchen.PrepareFood(order);

        }
    }
}
