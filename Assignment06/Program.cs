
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