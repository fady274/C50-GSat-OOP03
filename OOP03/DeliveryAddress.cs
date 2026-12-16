using System;
using System.Collections.Generic;
using System.Text;

namespace Delivery_Management_System
{
    internal struct DeliveryAddress
    {
        #region Fields

        string city = "UnKnown";
        string street ="Unknown";

        int buildingNumber;

        #endregion
        #region Propraties

        public string City
        {
            get { return city; }
            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                    city = value.Trim();
            }
        }
        public string Street
        {
            get { return street; }
            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                    street = value.Trim();
            }
        }

        public int BuildingNumber
        {
            get { return buildingNumber; }
            set
            {
                buildingNumber = value > 0 ? value : -1;
            }
        }

        #endregion

        #region Constructors
        public DeliveryAddress(string city, string street, int buildingNumber)
        {
            City = city;
            Street = street;
            BuildingNumber = buildingNumber;
        }
        #endregion

        #region Methods
        public string GetFullAddress()
        {
            return $"City : {City}\nStreet : {Street}\nBuilding number : {BuildingNumber}";
        }
        #endregion

    }
}
