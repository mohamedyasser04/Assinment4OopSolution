using Assinment4Oop.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace Assinment4Oop.Models
{
    public class DeliveryCenter
    {
        private Shipment[] shipments;

        public DeliveryCenter()
        {
            shipments = new Shipment[20];
        }

        public bool AddShipment(Shipment shipment)
        {
            for (int i = 0; i < shipments.Length; i++)
            {
                if (shipments[i] == null)
                {
                    shipments[i] = shipment;
                    return true;
                }
            }
            return false;
        }

        public void PrintAllShipments()
        {
            Console.WriteLine("Delivery Center");
            Console.WriteLine(new string('=', 50));
            foreach (var shipment in shipments)
            {
                if (shipment != null)
                {
                    shipment.PrintShipment();
                }
            }
        }

        public void PrintTrackingStatuses()
        {
            Console.WriteLine("\nTracking Status\n");
            foreach (var shipment in shipments)
            {
                if (shipment is ITrackable trackable)
                {
                    Console.WriteLine(trackable.GetTrackingStatus());
                }
            }
            Console.WriteLine(new string('=', 50));
        }
    }
}
