using System;
using System.Collections.Generic;
using System.Text;

namespace OOP_Session03
{
    internal sealed class CompletedShipment : Shipment
    {
        public DateTime DeliveredAt { get; set; }

        public CompletedShipment(
            string trackingCode,
            string description,
            double weight,
            decimal deliveryFee,
            DateTime deliveredAt,
            DeliveryAddress address)
            : base(trackingCode, description, weight, deliveryFee, address)
        {
            DeliveredAt = deliveredAt;
        }

        public override void PrintShipment()
        {
            base.PrintShipment();
            Console.WriteLine($"Delivered At  : {DeliveredAt:yyyy-MM-dd}");
        }

    }
}
