using System;
using System.Collections.Generic;
using System.Text;

namespace Delivery_Management_System
{
    internal static class DeliveryHelper
    {
        #region Methods

        public static void PrintShipmentDetails(Shipment shipment)
        {
            if (shipment is not null)
                shipment.PrintShipment();
        }

        #endregion
    }
}
