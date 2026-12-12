using System;
namespace CSharp_SolidPrinciples._5.withDPI
{
    // Abstraction (Interface)
    // Defines how a kitchen should prepare an order
    interface IFoodPreparationService
    {
        void PrepareFood(string order);
    }
    //Low-level module(Concrete implementation)

    class KitchenService : IFoodPreparationService
    {
        public void PrepareFood(string order)
        {
            Console.WriteLine($"Prepare {order} in the Main kitchen. this is used for morning orders.");
        }
    }
    //Low-level module(Concrete implementation)
    class ExternalKitchenService : IFoodPreparationService
    {
        public void PrepareFood(string order)
        {
            Console.WriteLine($"Prepare {order} in the External kitchen. this is handles for Night-Time orders.");
        }
    }
    // High-level module (Business logic)
    //high level class
    class OrderHandler
    {
        public IFoodPreparationService kitchenfoodTake;

        public OrderHandler(IFoodPreparationService foodPreparationService)
        {
            kitchenfoodTake = foodPreparationService;
        }
        public void TakeOrder(string order)
        {
            Console.WriteLine($"Server Taking Order {order}");
            kitchenfoodTake.PrepareFood(order);
        }
    }
    class Program
    {
        static void Main()
        {
            KitchenService service1 = new KitchenService();
            OrderHandler orderhandler = new OrderHandler(service1);
            orderhandler.TakeOrder("pizza");
        }
    }
}
