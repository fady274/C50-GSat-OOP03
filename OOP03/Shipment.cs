using System;
using System.Collections.Generic;
using System.Text;

namespace Delivery_Management_System
{
    internal class Shipment
    {
        #region Fields

        string trackingCode = "UnKnown";
        string description = "UnKnown";
        decimal weight =1;
        decimal deliveryFee = 50;
        #endregion

        #region Properties

        public DeliveryAddress Destination { get; set; }
        public string TrackingCode
        {
            get => trackingCode;
            private set
            {
                if (!string.IsNullOrWhiteSpace(value))
                    trackingCode = value.Trim();
            }
        } 

        public string Description
        {
            get => description;
            set
            {
                if (!String.IsNullOrWhiteSpace(value))
                    description = value.Trim();
            }
           
        }
        public decimal Weight
        {
            get => weight;
            set
            {
                if (value > 0)
                    weight = value;
            }
        }
        public decimal DeliveryFee
        {
            get => deliveryFee;
            private set
            {
                if (value > 0)
                    deliveryFee = value; 
            }
        }
       
        public virtual decimal EstimatedCost => DeliveryFee + ((decimal)Weight * 5);

        #endregion

        #region Constructors

        public Shipment (string trackingCode ,string description, decimal weight , decimal deliveryFee ,DeliveryAddress destination)
        {
            TrackingCode = trackingCode;
            Description = description;
            Weight = weight;
            DeliveryFee = deliveryFee;
            Destination = destination;
        }

        public Shipment(string trackingcode) : this(trackingcode, "UnKnown", 1, 50, default) 
        {  }


        #endregion

        #region Methods

        public void UpdateDeliveryFee(decimal newfee)
        {
            DeliveryFee = newfee;
        }

        public virtual void PrintShipment()
        {
            Console.WriteLine($"Delivary Info : \n{Destination.GetFullAddress()}\nTracking code : {TrackingCode}\n" +
                              $"Description : {Description}\nWeight : {Weight}\n" +
                              $"DeliveryFee : {DeliveryFee}\nEstimatedCost : {EstimatedCost}");
        }

        public void UpdateWeight(decimal weight)
        {
            Weight = weight;
        }

        public void UpdateWeight(decimal weight ,decimal extraPackingWeight )
        {
            if (extraPackingWeight > 0)
            Weight = weight + extraPackingWeight;
        }

        #endregion
    }
}
