using System;
using System.Collections.Generic;
using System.Text;

namespace OOP_Session03
{
    internal class DeliveryAddress
    {
        public string City { get; set; }
        public string Street { get; set; }
        public string BuildingNumber { get; set; }

        public DeliveryAddress(string city, string street, string buildingNumber)
        {
            City = city;
            Street = street;
            BuildingNumber = buildingNumber;
        }

        public override string ToString() => $"{BuildingNumber} {Street}, {City}";
    }
}
