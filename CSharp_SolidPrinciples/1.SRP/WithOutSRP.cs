using System;
namespace CSharp_SolidPrinciples.WithOutSRP
{
    /*-------------------------- Single Responsibility Principle ---------------------------*/
    class RestorentService
    {

        public void CookMeal()
        {
            Console.WriteLine("Meal Cooking");
        }
        public void ManageAccounding()
        {
            Console.WriteLine("Manage Accounding Activity");
        }
        public void CleanTable()
        {
            Console.WriteLine("Clean Table which already used Tables");
        }
        public void TakeOrders()
        {
            Console.WriteLine("Take Orders from customers");
        }
        public void ServeFood()
        {
            Console.WriteLine("Serve Food to customers");
        }

        public void HandlingRestorentTasks()
        {
            CookMeal();
            ManageAccounding();
            CleanTable();
            TakeOrders();
            ServeFood();
        }
       
    }
}
