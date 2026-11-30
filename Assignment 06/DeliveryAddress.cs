using System;
using System.Collections.Generic;
using System.Text;

namespace Assignment_06
{
    public struct DeliveryAddress
    {
        public string City;
        public string Street;
        public int BuildingNumber;


        public DeliveryAddress()
        {

        }
        public DeliveryAddress(string city, string street, int buildingNumber)
        {
            string City;
            string Street;
            int BuildingNumber;
        }

        public string GetFullAddress()
        {
            return $"{BuildingNumber} {Street} {City}";
        }
    }
}

