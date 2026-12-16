using System;
using System.Collections.Generic;
using System.Text;

namespace Delivery_Management_System
{
    internal class DeliveryCenter
    {
        #region Fields
            Shipment[] shipments;
            int size = 20;

            string centerName = "UnKnown";

        #endregion

        #region Propreties

        public Driver? Driver { get; set; }

        public string CenterName
        {
            get => centerName;
            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                    centerName = value;
            }
        }

        #endregion

        #region Constructors


        public DeliveryCenter(string centername)
        {
            CenterName = centername;
            shipments = new Shipment[size];
        }
        

        #endregion

        #region Indexers
        public Shipment? this[int idx]
        {
            get
            {
                if (idx >= 0 && idx < size && shipments[idx] is not null)
                    return shipments[idx];
                return default;
            }
            set
            {
                if (idx >= 0 && idx < size && value is not null)
                    shipments[idx] = value;
            }
        }

        public Shipment? this[string usercode]
        {
            get
            {
                for (int i = 0;i<size;++i)
                {
                    if (shipments[i] is not null && shipments[i].TrackingCode == usercode)
                        return shipments[i];
                }
                return default;
            }
        }
        #endregion

        #region Methods
        public bool AddShipment(Shipment ele)
        {
            for (int i = 0;i< size; ++i)
            {
                if (shipments[i] is null && ele is not null)
                {
                    shipments[i] = ele;
                    return true;
                }
            }
            return false;
        }

        public bool RemoveShipment(string TrackingCode)
        {
            for(int i = 0; i < size; ++i)
            {
                if (shipments[i] is not null && shipments[i].TrackingCode == TrackingCode)
                {
                    shipments[i] = null!;
                    return true;
                }
            }
            return false;
        }

        public void PrintAllShipments()
        {
            bool found = false;
            for(int i = 0; i < size; ++i)
            {
                if (shipments[i] is not null)
                {
                    found = true;
                    Console.WriteLine(shipments[i].GetType().Name);
                    shipments[i].PrintShipment();
                    Console.WriteLine("=============================================");
                }
            }
            if (!found)
                Console.WriteLine("There are no Shipments!");
        }

        #endregion

    }
}
