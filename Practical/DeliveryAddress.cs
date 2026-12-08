using System;
using System.Collections.Generic;
using System.Text;

namespace OopS1.Practical
{
    internal struct DeliveryAddress
    {
        string city;
        string street;
        int buildingNumber;

        public DeliveryAddress(string city, string street, int buildingNumber)
        {
            this.city = city;
            this.street = street;
            this.buildingNumber = buildingNumber;
        }
        public  string GetFullAddress()
        {
            return $"City: {city}, Street: {street}, Building Number: {buildingNumber}";
        }
        public override string ToString()
        {
            return GetFullAddress();//call method GetFullAddress()
        }
    }
}
