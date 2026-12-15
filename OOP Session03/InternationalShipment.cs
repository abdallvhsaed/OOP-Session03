using System;
using System.Collections.Generic;
using System.Text;

namespace OOP_Session03
{
    internal class InternationalShipment : Shipment
    {
        public string DestinationCountry { get; set; }
        public decimal CustomsFee { get; set; }

        public InternationalShipment(
            string trackingCode,
            string description,
            double weight,
            decimal deliveryFee,
            string destinationCountry,
            decimal customsFee,
            DeliveryAddress address)
            : base(trackingCode, description, weight, deliveryFee, address)
        {
            DestinationCountry = destinationCountry;
            CustomsFee = customsFee;
        }

        // DeliveryFee + (Weight * 5) + CustomsFee
        public override decimal EstimatedCost =>
            DeliveryFee + ((decimal)Weight * 5m) + CustomsFee;

        public override void PrintShipment()
        {
            Console.WriteLine("International Shipment");
            Console.WriteLine();
            Console.WriteLine($"Tracking Code     : {TrackingCode}");
            Console.WriteLine($"Description       : {Description}");
            Console.WriteLine($"Weight            : {Weight} KG");
            Console.WriteLine($"Delivery Fee      : {DeliveryFee} EGP");
            Console.WriteLine($"Destination Country : {DestinationCountry}");
            Console.WriteLine($"Customs Fee       : {CustomsFee} EGP");
            Console.WriteLine($"Estimated Cost    : {EstimatedCost} EGP");
        }

        // Virtual method to be overridden and sealed in PriorityInternationalShipment
        public virtual void GenerateCustomsReport()
        {
            Console.WriteLine($"Generating standard customs report for {DestinationCountry}...");
        }
    }
}
