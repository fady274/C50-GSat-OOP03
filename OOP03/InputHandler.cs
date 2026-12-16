using System;
using System.Collections.Generic;
using System.Text;

namespace Delivery_Management_System
{
    internal static class InputHandler
    {

        public static int GetInt(string InputNeed)
        {
            while (true)
            {
                Console.Write($"{InputNeed} : ");
                if (!int.TryParse(Console.ReadLine(), out int res))
                     Console.WriteLine("Invalid value , please try again");
                else
                    return res;
            }
        }
        public static decimal GetDecimal(string InputNeed)
        {
            while (true)
            {
                Console.Write($"{InputNeed} : ");
                if (!decimal.TryParse(Console.ReadLine(), out decimal res))
                    Console.WriteLine("Invalid value , please try again");
                else
                    return res;
            }
        }

        public static double GetDouble(string InputNeed)
        {
            while (true)
            {
                Console.Write($"{InputNeed} : ");
                if (!double.TryParse(Console.ReadLine(), out double res))
                    Console.WriteLine("Invalid value , please try again");
                else
                    return res;
            }
        }

        public static string GetString(string InputNeed)
        {
            while (true)
            {
                Console.WriteLine($"{InputNeed} : ");
                string userinput = Console.ReadLine()!;
                if (string.IsNullOrWhiteSpace(userinput))
                    Console.WriteLine("Invalid Input , please try again");
                else
                    return userinput;
            }
        }
        public static StandardShipment GetStanderedShipmentFromUser()
        {
            string TrackingCode = GetString("Tracking code");
            string Description = GetString("Description");
            decimal Weight = GetDecimal("Weight");
            decimal Fee = GetDecimal("Fee");
            string City = GetString("City");
            string Street = GetString("Street");
            int BuldingNumber = GetInt("BuldingNumber");
            
            return new StandardShipment(TrackingCode, Description, Weight, Fee,
                new DeliveryAddress(City, Street, BuldingNumber)); ;

        }
        public static ExpressShipment GetExpressShipment()
        {
            StandardShipment tempObj = GetStanderedShipmentFromUser();

            decimal extrafee = GetDecimal("Extra Fee");

            return  new ExpressShipment(tempObj.TrackingCode, tempObj.Description,
                tempObj.Weight, tempObj.DeliveryFee, tempObj.Destination, extrafee);
        }

        public static InternationalShipment GetInternationalShipment()
        {
            StandardShipment tempObj = GetStanderedShipmentFromUser();

            string DestinationCountry = GetString("Destination Country");
            decimal CustomsFee = GetDecimal("CustomsFee");

            return new InternationalShipment(tempObj.TrackingCode, tempObj.Description
                , tempObj.Weight, tempObj.DeliveryFee, tempObj.Destination, DestinationCountry, CustomsFee);
        }
    }
}
