using System;

namespace CSharp_SolidPrinciples.WithSRP
{
    /*-------------------------- Single Responsibility Principle ---------------------------*/
    class RestorentService
    {

       
        
       
        
        

        //public void HandlingRestorentTasks()
        //{
        //    CookMeal();
        //    ManageAccounding();
        //    CleanTable();
        //    TakeOrders();
        //    ServeFood();
        //}

    }
    class Cheff
    {
        public void CookMeal()
        {
            Console.WriteLine("Meal Cooking");
        }
    }
    class Accountent
    {
        public void ManageAccounding()
        {
            Console.WriteLine("Manage Accounding Activity");
        }
    }

    class Cleaner
    {
        public void CleanTable()
        {
            Console.WriteLine("Clean Table which already used Tables");
        }
    }

    class OrderTaker
    {
        public void TakeOrders()
        {
            Console.WriteLine("Take Orders from customers");
        }
    }

    class Waiter
    {
        public void ServeFood()
        {
            Console.WriteLine("Serve Food to customers");
        }
    }

}
