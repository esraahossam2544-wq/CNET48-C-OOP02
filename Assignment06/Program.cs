
// See https://aka.ms/new-console-template for more information
#region q1
//a) Difference between class and struct:

//Class is a reference type — stored on the Heap, and objects are passed by reference
//Struct is a value type — stored on the Stack, and passed by value (a copy is made)
//Classes support inheritance, structs do not (a struct cannot inherit from another struct or class)
//Classes always have an optional default constructor; structs always have an implicit parameterless constructor
//Modifying a struct creates a new copy of the data, while modifying a class object affects the same instance everywhere it's referenced

//b) Why classes are more suitable for large applications:

//They support inheritance, reducing code duplication .
//They support polymorphism, which is essential for flexibility in large systems
//Being a reference type makes handling large objects more efficient (no repeated copying like with structs)
//They support stronger encapsulation with advanced access modifiers
//Easier to maintain and scale as the project grows
#endregion
#region q2
//a) Which class is the parent class?
//Shipment is the parent class (base class).

//b) Which class is the child class?
//ExpressShipment is the child class (derived class), since it inherits from Shipment.

//c) What members are inherited by ExpressShipment?
//ExpressShipment inherits the TrackingCode property (public string, with get and set) from Shipment. It also has its own additional member, ExtraFee, which is not inherited but defined directly in ExpressShipment.

//d) Why is inheritance better than duplicating the same code in multiple classes?

//-Avoids code duplication — shared members like TrackingCode are written once in Shipment instead of repeated in every shipment type
//-Easier maintenance — if you need to change or fix something in TrackingCode, you only update it in one place (Shipment), and all child classes automatically get the update
//-Better organization — models the real-world relationship clearly (an ExpressShipment is a Shipment)
#endregion
#region part05
//using System;

//namespace Assignment06
//{
//    class Program
//    {
//        static void Main(string[] args)
//        {
//            // 1. Create a DeliveryCenter
//            DeliveryCenter center = new DeliveryCenter();

//            // 2. Read the center name from the user
//            Console.Write("Enter Delivery Center Name: ");
//            center.CenterName = Console.ReadLine();

//            // 3. Create one StandardShipment
//            Console.WriteLine("\n--- Standard Shipment ---");
//            Console.Write("Tracking Code: ");
//            string trackingCode1 = Console.ReadLine();
//            Console.Write("Description: ");
//            string description1 = Console.ReadLine();
//            Console.Write("Weight: ");
//            decimal weight1 = decimal.Parse(Console.ReadLine());
//            Console.Write("Delivery Fee: ");
//            decimal fee1 = decimal.Parse(Console.ReadLine());
//            Console.Write("City: ");
//            string city1 = Console.ReadLine();
//            Console.Write("Street: ");
//            string street1 = Console.ReadLine();
//            DeliveryAddress address1 = new DeliveryAddress(city1, street1);

//            StandardShipment standard = new StandardShipment(trackingCode1, description1, weight1, fee1, address1);

//            // 4. Create one ExpressShipment
//            Console.WriteLine("\n--- Express Shipment ---");
//            Console.Write("Tracking Code: ");
//            string trackingCode2 = Console.ReadLine();
//            Console.Write("Description: ");
//            string description2 = Console.ReadLine();
//            Console.Write("Weight: ");
//            decimal weight2 = decimal.Parse(Console.ReadLine());
//            Console.Write("Delivery Fee: ");
//            decimal fee2 = decimal.Parse(Console.ReadLine());
//            Console.Write("City: ");
//            string city2 = Console.ReadLine();
//            Console.Write("Street: ");
//            string street2 = Console.ReadLine();
//            DeliveryAddress address2 = new DeliveryAddress(city2, street2);
//            Console.Write("Extra Fee: ");
//            decimal extraFee = decimal.Parse(Console.ReadLine());

//            ExpressShipment express = new ExpressShipment(trackingCode2, description2, weight2, fee2, address2, extraFee);

//            // 5. Create one InternationalShipment
//            Console.WriteLine("\n--- International Shipment ---");
//            Console.Write("Tracking Code: ");
//            string trackingCode3 = Console.ReadLine();
//            Console.Write("Description: ");
//            string description3 = Console.ReadLine();
//            Console.Write("Weight: ");
//            decimal weight3 = decimal.Parse(Console.ReadLine());
//            Console.Write("Delivery Fee: ");
//            decimal fee3 = decimal.Parse(Console.ReadLine());
//            Console.Write("City: ");
//            string city3 = Console.ReadLine();
//            Console.Write("Street: ");
//            string street3 = Console.ReadLine();
//            DeliveryAddress address3 = new DeliveryAddress(city3, street3);
//            Console.Write("Destination Country: ");
//            string destinationCountry = Console.ReadLine();
//            Console.Write("Customs Fee: ");
//            decimal customsFee = decimal.Parse(Console.ReadLine());

//            InternationalShipment international = new InternationalShipment(trackingCode3, description3, weight3, fee3, address3, destinationCountry, customsFee);

//            // 6. Add the shipments to the delivery center
//            center.AddShipment(standard);
//            center.AddShipment(express);
//            center.AddShipment(international);

//            // 7. Print all shipments
//            Console.WriteLine("\n--- All Shipments ---");
//            center.PrintAllShipments();

//            // 8. Search for a shipment using the existing tracking code indexer
//            Console.Write("\nEnter tracking code to search: ");
//            string searchCode = Console.ReadLine();
//            Shipment found = center[searchCode];
//            if (found != null)
//            {
//                Console.WriteLine("Found:");
//                found.PrintShipment();
//            }
//            else
//            {
//                Console.WriteLine("Shipment not found.");
//            }

//            // 9. Remove one shipment using its tracking code
//            Console.Write("\nEnter tracking code to remove: ");
//            string removeCode = Console.ReadLine();
//            bool removed = center.RemoveShipment(removeCode);
//            Console.WriteLine(removed ? "Shipment removed." : "Shipment not found.");

//            // 10. Print the remaining shipments
//            Console.WriteLine("\n--- Remaining Shipments ---");
//            center.PrintAllShipments();
//        }
//    }
//}
#endregion