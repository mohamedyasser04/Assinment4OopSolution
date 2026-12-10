using Assinment4Oop.Interfaces;
using Assinment4Oop.Models;

namespace Assinment4Oop
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Q1 Abstraction
            //a) What is Abstraction in Object-Oriented Programming?
            /*Abstraction is the process of hiding the internal implementation details and showing only the essential features (functionality) to the user. 
               It focuses on "what" an object does rather than "how" it does it.
             */

            //b) Why is abstraction considered one of the four pillars of OOP?
            /*Because it reduces complexity by hiding unnecessary details, allowing developers to manage large systems easily. 
               It enables code reusability and helps in isolating the impact of changes (if implementation changes, the interface remains the same)
             */
            #endregion

            #region Q2 Abstract Classes vs. Interfaces
            //a) What is the difference between an Abstract Class and an Interface?
            /*Abstract Class: Can have both abstract methods (without body) and concrete methods (with body/implementation).
               It can have fields, constructors, and access modifiers (public, private, etc.). A class can inherit from only one abstract class.

	         *Interface: Traditionally contains only declarations (signatures) of methods, properties, events, etc.  
	             (No implementation, though C# 8+ allows default implementations). 
                  It cannot have fields or constructors. 
                  A class can implement multiple interfaces.
             */

            //b) When would you choose an Interface instead of an Abstract Class?
            /*Choose an Interface when you want to define a "can-do" capability or a contract that can be shared across unrelated classes. 
               Also, use it when you need multiple inheritance (since C# doesn't support multiple class inheritance).
             */

            //c) Can a class inherit from multiple abstract classes? Can it implement multiple interfaces?
            /*Inherit from multiple abstract classes: No. C# does not support multiple inheritance for classes 
               (whether abstract or concrete) to avoid the "Diamond Problem" (ambiguity).
	         * Implement multiple interfaces: Yes. A class can implement as many interfaces as needed.
             */
            #endregion

            #region Part 2
            DeliveryCenter center = new DeliveryCenter();
            DeliveryAddress addr = new DeliveryAddress("Cairo", "Tahrir", 15);

            StandardShipment std = new StandardShipment("SH001", "Laptop", 3, 80, addr);
            ExpressShipment exp = new ExpressShipment("SH002", "Mobile Phone", 2, 60, addr, 30);
            InternationalShipment intl = new InternationalShipment("SH003", "Television", 8, 120, addr, "Germany", 100);

            center.AddShipment(std);
            center.AddShipment(exp);
            center.AddShipment(intl);

            center.PrintAllShipments();

            center.PrintTrackingStatuses();

            Console.WriteLine("\nInsurance\n");
            Console.WriteLine($"Standard Shipment Insurance : {std.CalculateInsurance():F2} EGP");
            Console.WriteLine($"Express Shipment Insurance  : {exp.CalculateInsurance():F2} EGP");
            Console.WriteLine($"International Shipment Insurance : {intl.CalculateInsurance():F2} EGP");
            Console.WriteLine(new string('=', 50));

            Console.WriteLine("\nInterface Polymorphism Demonstrated Successfully.");

            ITrackable[] trackableShipments = { std, exp, intl };
            foreach (var item in trackableShipments)
            {}
            Console.ReadKey();
            #endregion
        }
    }
}
