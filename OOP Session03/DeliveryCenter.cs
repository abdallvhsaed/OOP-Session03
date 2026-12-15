using System;
using System.Collections.Generic;
using System.Text;

namespace OOP_Session03
{
    internal class DeliveryCenter
    {
        private readonly Shipment[] _shipments;
        private int _count;

        // Aggregation: Driver exists independently of DeliveryCenter
        public Driver Driver { get; set; }

        public DeliveryCenter(int capacity = 50)
        {
            _shipments = new Shipment[capacity];
            _count = 0;
        }

        // Indexer by integer index
        public Shipment this[int index]
        {
            get
            {
                if (index < 0 || index >= _count)
                    throw new IndexOutOfRangeException("Invalid shipment index.");
                return _shipments[index];
            }
            set
            {
                if (index < 0 || index >= _count)
                    throw new IndexOutOfRangeException("Invalid shipment index.");
                _shipments[index] = value;
            }
        }

        // Indexer by TrackingCode
        public Shipment this[string trackingCode]
        {
            get
            {
                for (int i = 0; i < _count; i++)
                {
                    if (_shipments[i].TrackingCode.Equals(trackingCode, StringComparison.OrdinalIgnoreCase))
                        return _shipments[i];
                }
                return null;
            }
        }

        public void AddShipment(Shipment shipment)
        {
            if (shipment == null) return;
            if (_count >= _shipments.Length)
                throw new InvalidOperationException("DeliveryCenter capacity is full.");

            _shipments[_count++] = shipment;
        }

        public bool RemoveShipment(string trackingCode)
        {
            for (int i = 0; i < _count; i++)
            {
                if (_shipments[i].TrackingCode.Equals(trackingCode, StringComparison.OrdinalIgnoreCase))
                {
                    for (int j = i; j < _count - 1; j++)
                    {
                        _shipments[j] = _shipments[j + 1];
                    }
                    _shipments[--_count] = null;
                    return true;
                }
            }
            return false;
        }

        // Dynamic binding: resolved per actual object type at runtime
        public void PrintAllShipments()
        {
            Console.WriteLine("----------------------------------------");
            Console.WriteLine("Delivery Center");
            Console.WriteLine("----------------------------------------");
            Console.WriteLine();
            Console.WriteLine($"Driver : {Driver?.FullName ?? "Unassigned"}");
            Console.WriteLine();
            Console.WriteLine("----------------------------------------");
            Console.WriteLine();

            for (int i = 0; i < _count; i++)
            {
                Shipment shipment = _shipments[i];
                shipment.PrintShipment();
                Console.WriteLine();
                Console.WriteLine("----------------------------------------");
                Console.WriteLine();
            }
        }
    }
}
