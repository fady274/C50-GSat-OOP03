using System;
using System.Collections.Generic;
using System.Text;

namespace Delivery_Management_System
{
    internal class InternationalShipment : Shipment
    {
        #region Feilds

        string destinationCountry = "UnKnown";
        decimal customsFee;

        #endregion

        #region Properties

        public string DestinationCountry
        {
            get => destinationCountry;
                set
            {
                if (!string.IsNullOrWhiteSpace(value))
                    destinationCountry = value.Trim();
            }
        }

        public decimal CustomsFee
        {
            get => customsFee;
            set
            {
                if (value >= 0)
                    customsFee = value;
            }
        }

        public override decimal EstimatedCost => base.EstimatedCost + CustomsFee;

        #endregion

        #region Constructors

        public InternationalShipment(string trackingCode, string description, decimal weight,
           decimal deliveryFee, DeliveryAddress destination, string destinationCountry ,decimal customsFee)
           : base(trackingCode, description, weight, deliveryFee, destination)
        {
            DestinationCountry = destinationCountry;
            CustomsFee = customsFee;
        }

        #endregion

        #region Methods

        public override void PrintShipment()
        {
            base.PrintShipment();
            Console.WriteLine($"DestinationCountry {DestinationCountry}\nCustomsFee :{CustomsFee}");
        }

        public virtual void GenerateCustomsReport()
        {
            Console.WriteLine($"Customs Report - Tracking Code: {TrackingCode}, Destination: {DestinationCountry}, Customs Fee: {CustomsFee}");
        }

        #endregion

    }
}
