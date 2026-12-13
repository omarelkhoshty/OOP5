#region Theoretical Questions
/*
Q1 Object Copying

a) What happens when you assign one object variable to another object
variable?

Only the reference gets copied. The reference is the address of the
object in the heap, so after the assignment both variables point to
the same object. If I change something through one of them, the other
one sees the change too.
Example:
  Shipment shipment2 = shipment1;
  shipment2.Description = "Tablet";   // shipment1 is "Tablet" too

b) Does assigning one object to another create a new object? Explain.

No. A class is a reference type, which means the variable only holds a
reference to the object. When we write shipment2 = shipment1, that
reference is copied. No constructor runs and nothing new is created in
the heap, so we have two variables for one object. We can check it:
  ReferenceEquals(shipment1, shipment2)   // True

c) What is the difference between copying an object and copying its
reference?

Copying the reference:
  shipment2 = shipment1;
- We still have one object, with two variables pointing to it.
- A change made through one variable shows up in the other.
- ReferenceEquals(shipment1, shipment2) gives True.

Copying the object:
  shipment2 = shipment1.CopyShipment();
- We get a second, separate object in the heap with the same values.
- Changing a property in one of them does not change it in the other.
- ReferenceEquals(shipment1, shipment2) gives False.

---------------------------------------------------------------------
Q2 Shallow Copy vs Deep Copy

a) What is a Shallow Copy?

It is a new object that takes its values from the original, field by
field. Value types are copied with their values, but for reference
types only the reference is copied. In C# we can make one with
MemberwiseClone().

b) What is a Deep Copy?

It is also a new object, but the objects inside it get copied as well.
Nothing that can be changed is shared, so the original and the copy
are fully independent.

c) What happens to reference-type members when a Shallow Copy is created?

They are shared. The original and the copy point to the same inner
object, so in this project changing copy.Destination.City changes
original.Destination.City as well.
string is a reference type too, but it can't be modified after it is
created, so sharing it causes no problem. If I give the copy a new
string, the original keeps its old one.

d) What happens to reference-type members when a Deep Copy is created?

Each one gets a new object with the same values. The copied shipment
has its own DeliveryAddress, so if I change the city in the copy, the
original stays as it was.

e) Give one situation where Deep Copy would be safer than Shallow Copy.

Repeating an old order. Say a customer orders again, so we copy the
old shipment and change the address from Cairo to Giza. With a shallow
copy the old shipment would change to Giza too, and its package would
go to the wrong place. With a deep copy the old one still says Cairo.

---------------------------------------------------------------------
Q3 Static Members
---------------------------------------------------------------------

a) What is a static field, and how is it different from an instance field?

Static field:
- Belongs to the class.
- All the objects share one copy of it.
- We access it using the class name.
- Example: TotalShipmentsCreated.

Instance field:
- Belongs to the object.
- Each object has its own copy with its own value.
- We access it through an object.
- Example: _trackingCode.

b) What is a static method? Can a static method directly access instance
members?

It is a method that belongs to the class, so we call it with the class
name and don't need to create an object first:
  Shipment.GetTotalShipmentsCreated();
No, it can't access instance members directly. There is no "this"
inside it, so it wouldn't know which object we mean. It can access
static members directly, but for instance members it needs an object
that was passed to it or created inside it.

c) What is a static constructor, and when is it executed?

It is a constructor for setting up the static data of the class. It
takes no parameters, has no access modifier, and we can't call it
ourselves. The runtime (CLR) calls it once, right before the first
object is created or the first static member is used.
In this project it runs when Main() calls GetTotalShipmentsCreated(),
before any shipment exists.

d) What is a static class? Can you create an object from a static class?

It is a class marked static, and it can only have static members. We
usually use it for helper methods, like Math and Console, or
DeliveryUtilities in this project.
No, we can't create an object from it, and no other class can inherit
from it.

---------------------------------------------------------------------
Q4 Extension Methods
---------------------------------------------------------------------

a) What is an Extension Method?

It is a static method that lets us add something to a type without
editing its code or inheriting from it. We call it like a normal
method on the object:
  shipment.GetSummary();
and the compiler changes that to:
  ShipmentExtensions.GetSummary(shipment);

b) What keyword must be used in the first parameter of an extension
method?

The "this" keyword, written before the type we are extending:
  public static string GetSummary(this Shipment shipment)

c) Where must an extension method be declared?

In a static class that is not nested and not generic, and the method
has to be static too. If that class is in a different namespace, we
need a "using" for it before we can call the method.

d) Can an extension method access private members of the class it extends?

No. The method is written outside the class, so it sees the same
things any other outside code sees. It can use public members, and
internal ones in the same project, but not private or protected ones.

---------------------------------------------------------------------
Q5 Partial Classes and Partial Methods
---------------------------------------------------------------------

a) What is a Partial Class?

It is one class split into several parts, each one marked with the
"partial" keyword. When we build the project, the compiler puts the
parts together as a single class. They all need the same name and have
to be in the same namespace and project.

b) Why would a developer split one class into multiple files?

- A big class is easier to read when each file has one job, like the
main data in Shipment.cs and the tracking in Shipment.Tracking.cs.
- Several developers can work on the same class with fewer merge
conflicts.
- Some tools generate code for us, like the Windows Forms designer and
EF Core. If our code is in a separate file, we don't lose it when
the tool generates its file again.

c) What is a Partial Method?

It is a method that has only its signature in one part of a partial
class and its body in another part. The first part can call it and
leave it to the other part to decide what happens, if anything:
  partial void OnTrackingStatusChanged(string newStatus);

d) What happens if a declared partial method has no implementation?

The compiler removes the declaration and every call to it. The program
still builds and runs, and nothing happens where the call was.
This works when the method returns void and has no access modifier and
no out parameters. Since C# 9 a partial method can have those or
return a value, but then it must have an implementation, otherwise we
get a compile error.
*/ 
#endregion



