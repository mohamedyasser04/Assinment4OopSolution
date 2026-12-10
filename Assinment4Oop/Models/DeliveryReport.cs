using Assinment4Oop.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace Assinment4Oop.Models
{
    public static class DeliveryReport
    {
        public static void PrintShipment(ITrackable shipment)
        {
            Console.WriteLine(shipment.GetTrackingStatus());
        }

        public static void PrintInsurance(IInsurable shipment)
        {
            Console.WriteLine($"Insurance Cost: {shipment.CalculateInsurance():F2} EGP");
        }
    }
}
