using System;
using System.Collections.Generic;
using System.Text;

namespace OOP_Session03
{
    internal class PriorityInternationalShipment : InternationalShipment
    {
        public PriorityInternationalShipment(
            string trackingCode,
            string description,
            double weight,
            decimal deliveryFee,
            string destinationCountry,
            decimal customsFee,
            DeliveryAddress address)
            : base(trackingCode, description, weight, deliveryFee, destinationCountry, customsFee, address)
        {
        }

        // Sealed override: prevents further overriding in deeper derived classes
        public sealed override void GenerateCustomsReport()
        {
            Console.WriteLine($"Generating PRIORITY customs report for {DestinationCountry}...");
        }
    }
}
