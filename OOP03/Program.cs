using Delivery_Management_System;

namespace OOP03
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Q01

            // a)  What is the difference between Method Overloading and Method Overriding?
            /*
                Method Overloading: Having multiple methods in the same class with the same name but different parameters
                  Resolved at compile-time.

                 Method Overriding: Redefining a parent class's method in a child class with the exact same signature 
                    (name and parameters) to provide a specific implementation. Resolved at runtime.
             */

            //==========================================================================================================
            // b)  What is the difference between Static Binding and Dynamic Binding?
            /*
             Static Binding : The connection between a method call and its definition is resolved at compiletime 
          
                Dynamic Binding : The connection is resolved at runtime based on the actual type of the object 
                
             */
            #endregion

            #region Q02

            // a)  What is the purpose of the sealed keyword when applied to a class? 
            /*
                It prevents inheritance, meaning no other class can inherit from it.
             */

            //====================================================================================================================
            // b)  What is the difference between a sealed class and a sealed method?
            /*
                Sealed Class: Cannot be inherited , no subclasses can be created from it.
                Sealed Method:  It allows the class itself to be inherited,
                 but prevents that specific method from being overridden further by subclasses.
             */

            //===================================================================================================================
            //c) Can a sealed method be overridden? Why?
            /*
                No. Applying sealed to an overridden method explicitly stops the inheritance chain for that method,
                locking its implementation so derived classes cannot modify it
             */

            #endregion

            #region Part 02

            Console.WriteLine("==========================================");
            Console.WriteLine("Delivery Center Setup");
            Console.WriteLine("==========================================");

            // a
            Console.WriteLine("Enter Driver Details:");
            int driverId = InputHandler.GetInt("Driver ID");
            string driverName = InputHandler.GetString("Driver Full Name");
            string driverPhone = InputHandler.GetString("Driver Phone Number");
            Driver driver = new Driver(driverId, driverName, driverPhone);

            // b
            string centerName = InputHandler.GetString("Delivery Center Name");
            DeliveryCenter center = new DeliveryCenter(centerName);

            // c
            center.Driver = driver;
            Console.WriteLine($"Driver : {center.Driver.FullName}");
            Console.WriteLine("------------------------------------------");

            // d, e, f
            Console.WriteLine("Enter Standard Shipment Details:");
            StandardShipment standard = InputHandler.GetStanderedShipmentFromUser();

            Console.WriteLine("Enter Express Shipment Details:");
            ExpressShipment express = InputHandler.GetExpressShipment();

            Console.WriteLine("Enter International Shipment Details:");
            InternationalShipment international = InputHandler.GetInternationalShipment();

            // g
            center.AddShipment(standard);
            center.AddShipment(express);
            center.AddShipment(international);

            // h
            Console.WriteLine("==========================================");
            Console.WriteLine($"Delivery Center : {center.CenterName}");
            Console.WriteLine($"Driver : {center.Driver.FullName}");
            Console.WriteLine("==========================================");
            center.PrintAllShipments();

            // i
            Console.WriteLine("Printing Using DeliveryHelper");
            DeliveryHelper.PrintShipmentDetails(standard);
            Console.WriteLine("------------------------------------------");
            DeliveryHelper.PrintShipmentDetails(express);
            Console.WriteLine("------------------------------------------");
            DeliveryHelper.PrintShipmentDetails(international);
            Console.WriteLine("==========================================");

            // j
            Console.WriteLine("Updating Weight");
            Console.WriteLine($"Original Weight : {standard.Weight} KG");

            decimal newWeight = InputHandler.GetDecimal("New Weight");
            standard.UpdateWeight(newWeight);
            Console.WriteLine($"Updated Weight : {standard.Weight} KG");

            decimal extraPackingWeight = InputHandler.GetDecimal("Extra Packing Weight");
            standard.UpdateWeight(newWeight, extraPackingWeight);
            Console.WriteLine($"Updated Weight After Packing : {standard.Weight} KG");
            Console.WriteLine("==========================================");

            // k
            Console.WriteLine("Printing Using Shipment[]");
            Shipment[] mixedShipments = { standard, express, international };
            foreach (Shipment s in mixedShipments)
            {
                s.PrintShipment();
                Console.WriteLine("------------------------------------------");
            }
            Console.WriteLine("==========================================");

            // l
            Console.WriteLine("Enter Completed Shipment Details:");
            StandardShipment tempCompleted = InputHandler.GetStanderedShipmentFromUser();
            CompletedShipment completed = new CompletedShipment(
                tempCompleted.TrackingCode, tempCompleted.Description,
                tempCompleted.Weight, tempCompleted.DeliveryFee, tempCompleted.Destination);
            completed.PrintShipment();

            Console.WriteLine("------------------------------------------");

            Console.WriteLine("Enter Priority International Shipment Details:");
            InternationalShipment tempPriority = InputHandler.GetInternationalShipment();
            PriorityInternationalShipment priority = new PriorityInternationalShipment(
                tempPriority.TrackingCode, tempPriority.Description,
                tempPriority.Weight, tempPriority.DeliveryFee, tempPriority.Destination,
                tempPriority.DestinationCountry, tempPriority.CustomsFee);
            priority.GenerateCustomsReport();

            #endregion
        }
    }
}
