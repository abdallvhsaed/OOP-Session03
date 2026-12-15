using System;
using System.Collections.Generic;
using System.Text;

namespace OOP_Session03
{
    internal class Shipment
    {
        public string TrackingCode { get; set; }
        public string Description { get; set; }
        public double Weight { get; set; }
        public decimal DeliveryFee { get; set; }

       
        public DeliveryAddress Address { get; private set; }

        public Shipment(
            string trackingCode,
            string description,
            double weight,
            decimal deliveryFee,
            DeliveryAddress address)
        {
            TrackingCode = trackingCode;
            Description = description;
            Weight = weight;
            DeliveryFee = deliveryFee;
            Address = address ?? new DeliveryAddress("Unknown", "Unknown", "0");
        }

        
        public virtual decimal EstimatedCost => DeliveryFee + (decimal)Weight * 5m;

        
        public virtual void PrintShipment()
        {
            Console.WriteLine($"Tracking Code : {TrackingCode}");
            Console.WriteLine($"Description   : {Description}");
            Console.WriteLine($"Weight        : {Weight} KG");
            Console.WriteLine($"Delivery Fee  : {DeliveryFee} EGP");
            Console.WriteLine($"Estimated Cost: {EstimatedCost} EGP");
        }

       

       
        public void UpdateWeight(double newWeight)
        {
            if (newWeight >= 0)
                Weight = newWeight;
        }

        // 2) Updates the shipment weight after adding extra packing weight
        public void UpdateWeight(double newWeight, double extraPackingWeight)
        {
            if (newWeight >= 0 && extraPackingWeight >= 0)
                Weight = newWeight + extraPackingWeight;
        }
    }
}