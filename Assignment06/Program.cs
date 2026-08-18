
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
#region Assignment3 practical***
//            // a. Create a Driver
//            Driver driver = new Driver("D001", "Mohamed Ali", "01012345678");

//            // b. Create a DeliveryCenter
//            DeliveryCenter center = new DeliveryCenter();
//            Console.Write("Enter Delivery Center Name: ");
//            center.CenterName = Console.ReadLine();

//            // c. Assign the Driver to the DeliveryCenter
//            center.Driver = driver;

//            // d. Create one StandardShipment
//            DeliveryAddress address1 = new DeliveryAddress("Cairo", "Street 1");
//            StandardShipment standard = new StandardShipment("STD001", "Books", 2, 20, address1);

//            // e. Create one ExpressShipment
//            DeliveryAddress address2 = new DeliveryAddress("Giza", "Street 2");
//            ExpressShipment express = new ExpressShipment("EXP001", "Electronics", 3, 30, address2, 15);

//            // f. Create one InternationalShipment
//            DeliveryAddress address3 = new DeliveryAddress("Alex", "Street 3");
//            InternationalShipment international = new InternationalShipment("INT001", "Clothes", 5, 50, address3, "Germany", 40);

//            // g. Add all shipments to the DeliveryCenter
//            center.AddShipment(standard);
//            center.AddShipment(express);
//            center.AddShipment(international);

//            // h. Print all shipments using PrintAllShipments()
//            Console.WriteLine("\n--- All Shipments (PrintAllShipments) ---");
//            center.PrintAllShipments();

//            // i. Call DeliveryHelper.PrintShipmentDetails() for each shipment
//            Console.WriteLine("\n--- Using DeliveryHelper ---");
//            DeliveryHelper.PrintShipmentDetails(standard);
//            DeliveryHelper.PrintShipmentDetails(express);
//            DeliveryHelper.PrintShipmentDetails(international);

//            // j. Demonstrate both versions of UpdateWeight()
//            Console.WriteLine("\n--- UpdateWeight Demonstration ---");
//            standard.UpdateWeight(10);
//            Console.WriteLine($"After UpdateWeight(10): Weight = {standard.Weight}");

//            express.UpdateWeight(10, 2);
//            Console.WriteLine($"After UpdateWeight(10, 2): Weight = {express.Weight}");

//            // k. Build a Shipment[] holding mixed types and print all of them in a loop
//            Console.WriteLine("\n--- Mixed Shipment Array ---");
//            Shipment[] mixedShipments = new Shipment[] { standard, express, international };
//            foreach (Shipment s in mixedShipments)
//            {
//                s.PrintShipment();
//            }
//            Console.WriteLine("\n--- Sealed Class Demonstration ---");
//            CompletedShipment completed = new CompletedShipment("CMP001", "Finished Order", 1, 10, address1);
//            completed.PrintShipment();
//            // CompletedShipment is sealed: no class can inherit from it (e.g. "class X : CompletedShipment" would fail to compile)

//            Console.WriteLine("\n--- Sealed Method Demonstration ---");
//            PriorityInternationalShipment priority = new PriorityInternationalShipment("PRI001", "Urgent Package", 4, 60, address3, "France", 45);
//            Console.WriteLine(priority.GenerateCustomsReport());
//            // GenerateCustomsReport() is sealed in PriorityInternationalShipment: 
//            // any class inheriting from it cannot override this method again
//        }
//    }
//}
#region theoritical
////q1 a
////Method Overloading:

////Creating more than one method with the same name in the same class, but with different parameters (in number or type)
////Resolved at compile time
////Has nothing to do with inheritance

////Method Overriding:

////Replacing the implementation of a method inherited from a parent class in a child class
////Requires the parent method to be virtual and the child to use override
////Same name, exact same parameters
////Resolved at runtime
////b
////static Binding(Early Binding):

////The compiler decides which method to call at compile time
////Happens with regular (non-virtual) methods, and all overloaded methods

////Dynamic Binding (Late Binding):

////The method to call is decided at runtime, based on the actual type of the object
////Only happens with virtual + override (this is the foundation of polymorphism)
////q2 
////A sealed class means no other class can inherit from it.
////
////b) Difference between a sealed class and a sealed method:

////A sealed class blocks inheritance from the entire class — no other class can inherit from it at all, 
////    meaning none of its members can be extended or overridden by any subclass, because there simply can't be a subclass.

////A sealed method only blocks overriding of that one specific method. The rest of the class can still be inherited from normally, 
////    and any other virtual methods in it remain free to be overridden — only that particular sealed method is locked from further overriding.
////c
////No, it cannot. 
////    That's exactly the purpose of the sealed keyword — it stops the override chain at that point. 
////    Once a method (which was already overridden once) is marked sealed, any class that inherits from that point onward is not allowed to override it again.
////    This is used when you want to guarantee that a specific piece of behavior stays fixed and unchangeable at every further level of inheritance,
////    no matter how many more subclasses get created later.
#endregion
#region Theoritical Part
//a) What is Abstraction in Object-Oriented Programming?

//Abstraction means hiding the internal implementation details of an object and exposing only the essential features or behaviors
//    that are relevant to the user of that object. Instead of showing how something works, you only expose what it does.

//In C#, abstraction is achieved through abstract classes and interfaces — they define what a class must do, without specifying 
//how it does it. The actual implementation is left to the derived classes.
//b) Why is abstraction considered one of the four pillars of OOP?

//Abstraction is one of the four pillars (alongside Encapsulation, Inheritance, and Polymorphism) because it:
//Reduces complexity — the user of a class only needs to know what it can do, not the internal logic behind it
//Improves maintainability — implementation details can change internally 
//without affecting the code that uses the class, as long as the exposed structure stays the same
//Enforces a contract — abstract classes and interfaces force derived classes to provide their own implementation of specific members,
//    ensuring consistency across different types
//Supports scalability — as seen in your project, new shipment types can be added later
//question02

//a) Difference between an Abstract Class and an Interface:

//An abstract class can contain fully implemented methods with a body, alongside abstract members that must be implemented by derived classes. 
//    It can also hold fields and properties with actual state (values), and it's allowed to have constructors. Regarding inheritance, \
//    a class can only inherit from one abstract class,
//    since C# doesn't support multiple class inheritance. Access modifiers like public, protected, and private can be freely used on its members.

//An interface, on the other hand, traditionally only declares method signatures without any implementation (before C# 8) and cannot hold fields or 
//    properties with actual values — only property declarations. It cannot have constructors, and all its members are implicitly public. 
//    Unlike abstract classes, a class can implement multiple interfaces at the same time, which makes interfaces useful for
//    defining shared capabilities across unrelated classes.

//b) When would you choose an Interface instead of an Abstract Class?

//You choose an Interface when:

//You need to define a capability that unrelated classes can share, regardless of their inheritance hierarchy,
//    even though they don't share a common parent class)
//The class already inherits from another class (since C# doesn't allow multiple inheritance of classes, but does allow implementing multiple interfaces)
//You only need to define what must be done, with no shared implementation or state between the classes

//You choose an Abstract Class when:

//The derived classes share common state or behavior that you want to implement once and reuse (like TrackingCode, Weight, or a shared constructor)
//You want to enforce a strong "is-a" relationship .
//c) Can a class inherit from multiple abstract classes? Can it implement multiple interfaces?

//No, a class cannot inherit from multiple abstract classes — C# only supports single inheritance for classes (abstract or not).
//    A class can only have one direct base class.
//Yes, a class can implement multiple interfaces — there's no limit on how many interfaces a single class can implement.


#endregion
#region practical oop04
using Assignment06;
using CNET48;

static void Main(string[] args)
{
    // a, b, c. Create instances of shipments
    StandardShipment standard = new StandardShipment("SH-101", "Cairo", 500m);
    ExpressShipment express = new ExpressShipment("SH-102", "Alexandria", 800m);
    InternationalShipment international = new InternationalShipment("SH-103", "Dubai", 2000m);

    // d. Add all shipments to DeliveryCenter
    DeliveryCenter center = new DeliveryCenter();
    center.AddShipment(standard);
    center.AddShipment(express);
    center.AddShipment(international);

    // e. Print all shipment details
    Console.WriteLine("=== All Shipments Details ===");
    center.PrintAllShipments();

    // f. Print tracking status of every shipment via DeliveryReport / DeliveryCenter
    Console.WriteLine("\n=== Tracking Statuses via DeliveryReport ===");
    DeliveryReport.PrintShipment(standard);
    DeliveryReport.PrintShipment(express);
    DeliveryReport.PrintShipment(international);

    // g. Print insurance cost of every shipment via DeliveryReport
    Console.WriteLine("\n=== Insurance Costs via DeliveryReport ===");
    DeliveryReport.PrintInsurance(standard);
    DeliveryReport.PrintInsurance(express);
    DeliveryReport.PrintInsurance(international);

    // h. Store in ITrackable[] array and print tracking statuses
    Console.WriteLine("\n=== ITrackable Polymorphism ===");
    ITrackable[] trackableItems = new ITrackable[] { standard, express, international };
    foreach (ITrackable item in trackableItems)
    {
        Console.WriteLine(item.GetTrackingStatus());
    }

    // i. Store in IInsurable[] array and print insurance values
    Console.WriteLine("\n=== IInsurable Polymorphism ===");
    IInsurable[] insurableItems = new IInsurable[] { standard, express, international };
    foreach (IInsurable item in insurableItems)
    {
        Console.WriteLine($"Insurance: {item.CalculateInsurance():C}");
    }
}
#endregion
