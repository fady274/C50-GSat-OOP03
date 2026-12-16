using System;
using System.Collections.Generic;
using System.Text;

namespace Delivery_Management_System
{
    internal class Driver
    {
        #region Fields

        int driverId;
        string fullName = "UnKnown";
        string phoneNumber = "UnKnown";

        #endregion

        #region Properties

        public int DriverId
        {
            get => driverId;
            set
            {
                if (value > 0)
                    driverId = value;
            }
        }

        public string FullName
        {
            get => fullName;
            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                    fullName = value.Trim();
            }
        }

        public string PhoneNumber
        {
            get => phoneNumber;
            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                    phoneNumber = value.Trim();
            }
        }

        #endregion

        #region Constructors

        public Driver(int driverId, string fullName, string phoneNumber)
        {
            DriverId = driverId;
            FullName = fullName;
            PhoneNumber = phoneNumber;
        }

        #endregion
    }
}
