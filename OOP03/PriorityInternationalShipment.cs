using System;
using System.Collections.Generic;
using System.Text;

namespace Delivery_Management_System
{
    internal class PriorityInternationalShipment : InternationalShipment
    {
        #region Constructors

        public PriorityInternationalShipment(string trackingCode, string description, decimal weight,
            decimal deliveryFee, DeliveryAddress destination, string destinationCountry, decimal customsFee)
            : base(trackingCode, description, weight, deliveryFee, destination, destinationCountry, customsFee)
        { }

        #endregion

        #region Methods

        public sealed override void GenerateCustomsReport()
        {
            Console.WriteLine($"[PRIORITY] Customs Report - Tracking Code: {TrackingCode}, Destination: {DestinationCountry}, Customs Fee: {CustomsFee}");
        }

        #endregion
    }
}
