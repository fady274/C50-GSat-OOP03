using System;
using System.Collections.Generic;
using System.Text;

namespace Delivery_Management_System
{
    internal class ExpressShipment : Shipment
    {
        #region Fields

        decimal extrafee;

        #endregion
        #region Properties

        public decimal ExtraFee
        {
            get => extrafee;
            set
            {
                if (value >= 0)
                    extrafee = value;
            }
        }

        public override decimal EstimatedCost => base.EstimatedCost + extrafee;

        #endregion
        #region Constructors

        public ExpressShipment(string trackingCode, string description, decimal weight,
            decimal deliveryFee, DeliveryAddress destination, decimal extrafee) 
            : base(trackingCode, description, weight, deliveryFee, destination)
        {
            ExtraFee = extrafee;        
        }

        #endregion

        #region Methods
        public override void PrintShipment()
        {
            base.PrintShipment();
            Console.WriteLine($"ExtraFee : {ExtraFee}");
        }

        #endregion

    }
}
