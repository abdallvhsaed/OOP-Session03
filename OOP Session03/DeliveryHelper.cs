using System;
using System.Collections.Generic;
using System.Text;

namespace OOP_Session03
{
    internal class DeliveryHelper
    {

        public static void PrintShipmentDetails(Shipment shipment)
        {
            if (shipment == null) return;

            shipment.PrintShipment();

            string label = shipment switch
            {
                StandardShipment => "Standard Shipment Printed Successfully.",
                ExpressShipment => "Express Shipment Printed Successfully.",
                InternationalShipment => "International Shipment Printed Successfully.",
                CompletedShipment => "Completed Shipment Printed Successfully.",
                _ => "Shipment Printed Successfully."
            };

            Console.WriteLine(label);
            Console.WriteLine();
        }
    }
}
