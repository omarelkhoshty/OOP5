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

#region Technical
namespace OOP5
{
    public enum ShipmentStatus
    {
        Ready,
        InTransit,
        OutForDelivery,
        Delivered
    }

    public class DeliveryAddress
    {
        private string _street = string.Empty;
        private string _city = string.Empty;
        private string _country = string.Empty;

        public string Street
        {
            get => _street;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Street cannot be empty.");
                _street = value.Trim();
            }
        }

        public string City
        {
            get => _city;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("City cannot be empty.");
                _city = value.Trim();
            }
        }

        public string Country
        {
            get => _country;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Country cannot be empty.");
                _country = value.Trim();
            }
        }

        public DeliveryAddress(string street, string city, string country = "Egypt")
        {
            Street = street;
            City = city;
            Country = country;
        }

        public override string ToString() => $"{Street}, {City}, {Country}";
    }

    public interface ITrackable
    {
        string GetTrackingStatus();
    }

    public interface IInsurable
    {
        decimal CalculateInsurance();
    }

    public abstract partial class Shipment
    {
        private static int TotalShipmentsCreated;

        private string _trackingCode = string.Empty;
        private string _description = string.Empty;
        private decimal _weight;
        private decimal _deliveryFee;
        private DeliveryAddress _destination = null!;

        public string TrackingCode
        {
            get => _trackingCode;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Tracking code cannot be empty.");
                _trackingCode = value.Trim().ToUpper();
            }
        }

        public string Description
        {
            get => _description;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Description cannot be empty.");
                _description = value.Trim();
            }
        }

        public decimal Weight
        {
            get => _weight;
            set
            {
                if (value <= 0)
                    throw new ArgumentException("Weight must be greater than zero.");
                _weight = value;
            }
        }

        public decimal DeliveryFee
        {
            get => _deliveryFee;
            set
            {
                if (value < 0)
                    throw new ArgumentException("Delivery fee cannot be negative.");
                _deliveryFee = value;
            }
        }

        public DeliveryAddress Destination
        {
            get => _destination;
            set => _destination = value ?? throw new ArgumentNullException(nameof(Destination), "Destination is required.");
        }

        static Shipment()
        {
            TotalShipmentsCreated = 0;
            Console.WriteLine("Shipment System Initialized");
        }

        protected Shipment(string trackingCode, string description, decimal weight,
                           decimal deliveryFee, DeliveryAddress destination)
        {
            TrackingCode = trackingCode;
            Description = description;
            Weight = weight;
            DeliveryFee = deliveryFee;
            Destination = destination;

            TotalShipmentsCreated++;
        }

        public abstract decimal EstimatedCost { get; }
        public abstract void PrintShipment();

        public abstract string ShipmentType { get; }

        public static int GetTotalShipmentsCreated() => TotalShipmentsCreated;

        public Shipment CopyShipment() => DeepCopy();

        public Shipment ShallowCopy() => (Shipment)MemberwiseClone();

        public Shipment DeepCopy()
        {
            Shipment copy = (Shipment)MemberwiseClone();
            copy.Destination = new DeliveryAddress(Destination.Street, Destination.City, Destination.Country);
            return copy;
        }

        partial void OnTrackingStatusChanged(string newStatus)
        {
            Console.WriteLine($"Tracking status changed to: {newStatus}");
        }

        protected static string Money(decimal amount) => $"{amount:0.##} EGP";
    }

    public abstract partial class Shipment
    {
        public ShipmentStatus Status { get; private set; } = ShipmentStatus.Ready;

        public string StatusText => Status switch
        {
            ShipmentStatus.Ready => "Ready",
            ShipmentStatus.InTransit => "In Transit",
            ShipmentStatus.OutForDelivery => "Out For Delivery",
            ShipmentStatus.Delivered => "Delivered",
            _ => "Unknown"
        };

        partial void OnTrackingStatusChanged(string newStatus);

        public void UpdateTrackingStatus(ShipmentStatus newStatus)
        {
            if (newStatus == Status) return;

            Status = newStatus;
            OnTrackingStatusChanged(StatusText);
        }

        public void UpdateStatus(ShipmentStatus newStatus) => UpdateTrackingStatus(newStatus);

        public string GetTrackingStatus() => Status switch
        {
            ShipmentStatus.Ready => $"Shipment {TrackingCode} is Ready.",
            ShipmentStatus.InTransit => $"Shipment {TrackingCode} is In Transit.",
            ShipmentStatus.OutForDelivery => $"Shipment {TrackingCode} is Out for Delivery.",
            ShipmentStatus.Delivered => $"Shipment {TrackingCode} has been Delivered.",
            _ => $"Shipment {TrackingCode} status is unknown."
        };
    }

    public class StandardShipment : Shipment, ITrackable, IInsurable
    {
        public const decimal PricePerKg = 10m;
        public const decimal InsuranceRate = 0.05m;

        public StandardShipment(string trackingCode, string description, decimal weight,
                                decimal deliveryFee, DeliveryAddress destination)
            : base(trackingCode, description, weight, deliveryFee, destination)
        {
        }

        public override string ShipmentType => "Standard Shipment";

        public override decimal EstimatedCost => DeliveryFee + Weight * PricePerKg;

        public override void PrintShipment()
        {
            Console.WriteLine(ShipmentType);
            Console.WriteLine();
            Console.WriteLine($"Tracking Code : {TrackingCode}");
            Console.WriteLine($"Description   : {Description}");
            Console.WriteLine($"Estimated Cost: {Money(EstimatedCost)}");
        }

        public decimal CalculateInsurance() => Math.Round(EstimatedCost * InsuranceRate, 2);
    }

    public class ExpressShipment : Shipment, ITrackable, IInsurable
    {
        public const decimal PricePerKg = 10m;
        public const decimal InsuranceRate = 0.08m;

        private decimal _extraFee;

        public decimal ExtraFee
        {
            get => _extraFee;
            set
            {
                if (value < 0)
                    throw new ArgumentException("Extra fee cannot be negative.");
                _extraFee = value;
            }
        }

        public ExpressShipment(string trackingCode, string description, decimal weight,
                               decimal deliveryFee, DeliveryAddress destination, decimal extraFee)
            : base(trackingCode, description, weight, deliveryFee, destination)
        {
            ExtraFee = extraFee;
        }

        public override string ShipmentType => "Express Shipment";

        public override decimal EstimatedCost => DeliveryFee + Weight * PricePerKg + ExtraFee;

        public override void PrintShipment()
        {
            Console.WriteLine(ShipmentType);
            Console.WriteLine();
            Console.WriteLine($"Tracking Code : {TrackingCode}");
            Console.WriteLine($"Extra Fee     : {Money(ExtraFee)}");
            Console.WriteLine($"Estimated Cost: {Money(EstimatedCost)}");
        }

        public decimal CalculateInsurance() => Math.Round(EstimatedCost * InsuranceRate, 2);
    }

    public class InternationalShipment : Shipment, ITrackable, IInsurable
    {
        public const decimal PricePerKg = 10m;
        public const decimal InsuranceRate = 0.12m;

        private decimal _customsFee;

        public decimal CustomsFee
        {
            get => _customsFee;
            set
            {
                if (value < 0)
                    throw new ArgumentException("Customs fee cannot be negative.");
                _customsFee = value;
            }
        }

        public string DestinationCountry => Destination.Country;

        public InternationalShipment(string trackingCode, string description, decimal weight,
                                     decimal deliveryFee, DeliveryAddress destination, decimal customsFee)
            : base(trackingCode, description, weight, deliveryFee, destination)
        {
            if (destination.Country.Equals("Egypt", StringComparison.OrdinalIgnoreCase))
                throw new ArgumentException("International shipments must go outside Egypt.");
            CustomsFee = customsFee;
        }

        public override string ShipmentType => "International Shipment";

        public override decimal EstimatedCost => DeliveryFee + Weight * PricePerKg + CustomsFee;

        public override void PrintShipment()
        {
            Console.WriteLine(ShipmentType);
            Console.WriteLine();
            Console.WriteLine($"Tracking Code        : {TrackingCode}");
            Console.WriteLine($"Destination Country  : {DestinationCountry}");
            Console.WriteLine($"Estimated Cost       : {Money(EstimatedCost)}");
        }

        public decimal CalculateInsurance() => Math.Round(EstimatedCost * InsuranceRate, 2);
    }

    public static class DeliveryUtilities
    {
        public static void PrintSeparator(char symbol = '=') => Console.WriteLine(new string(symbol, 42));

        public static void PrintSystemTitle(string title = "Delivery Center", char symbol = '=')
        {
            PrintSeparator(symbol);
            Console.WriteLine(title);
            PrintSeparator(symbol);
            Console.WriteLine();
        }
    }

    public static class ShipmentExtensions
    {
        public static string GetSummary(this Shipment shipment)
        {
            string type = shipment.ShipmentType.Replace(" Shipment", "");
            return $"{shipment.TrackingCode} | {type} | {shipment.Weight:0.##} KG | {shipment.StatusText}";
        }

        public static bool IsDelivered(this Shipment shipment) => shipment.Status == ShipmentStatus.Delivered;
    }

    public class DeliveryReport
    {
        public void PrintShipment(ITrackable shipment)
        {
            ArgumentNullException.ThrowIfNull(shipment);
            Console.WriteLine(shipment.GetTrackingStatus());
            Console.WriteLine();
        }

        public void PrintInsurance(IInsurable shipment)
        {
            ArgumentNullException.ThrowIfNull(shipment);
            string name = shipment is Shipment s ? s.ShipmentType : shipment.GetType().Name;
            Console.WriteLine($"{name} Insurance : {shipment.CalculateInsurance():F2} EGP");
            Console.WriteLine();
        }
    }

    public class DeliveryCenter
    {
        private readonly List<Shipment> _shipments = new();

        public string Name { get; }
        public int Count => _shipments.Count;
        public IReadOnlyList<Shipment> Shipments => _shipments.AsReadOnly();

        public DeliveryCenter(string name = "Delivery Center")
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new ArgumentException("Center name cannot be empty.");
            Name = name;
        }

        public void AddShipment(Shipment shipment)
        {
            ArgumentNullException.ThrowIfNull(shipment);
            if (FindShipment(shipment.TrackingCode) is not null)
                throw new InvalidOperationException($"A shipment with code {shipment.TrackingCode} already exists.");
            _shipments.Add(shipment);
        }

        public bool RemoveShipment(string trackingCode)
        {
            Shipment? shipment = FindShipment(trackingCode);
            return shipment is not null && _shipments.Remove(shipment);
        }

        public Shipment? FindShipment(string trackingCode)
        {
            if (string.IsNullOrWhiteSpace(trackingCode)) return null;
            return _shipments.FirstOrDefault(s =>
                s.TrackingCode.Equals(trackingCode.Trim(), StringComparison.OrdinalIgnoreCase));
        }

        public decimal CalculateTotalEstimatedCost() => _shipments.Sum(s => s.EstimatedCost);

        public void PrintAllShipments()
        {
            for (int i = 0; i < _shipments.Count; i++)
            {
                _shipments[i].PrintShipment();
                if (i < _shipments.Count - 1)
                {
                    Console.WriteLine();
                    DeliveryUtilities.PrintSeparator('-');
                    Console.WriteLine();
                }
            }
        }

        public void PrintTrackingStatuses()
        {
            foreach (Shipment shipment in _shipments)
            {
                if (shipment is ITrackable trackable)
                {
                    Console.WriteLine(trackable.GetTrackingStatus());
                    Console.WriteLine();
                }
            }
        }
    }

    internal class Program
    {
        static void Main(string[] args)
        {
            DeliveryUtilities.PrintSystemTitle("Smart Delivery Management System");

            int totalAtStart = Shipment.GetTotalShipmentsCreated();
            Console.WriteLine($"Total Shipments Created : {totalAtStart}");
            Console.WriteLine();

            DeliveryUtilities.PrintSystemTitle("Creating Shipments...");

            var standard = new StandardShipment("SH001", "Laptop", 3m, 75m,
                new DeliveryAddress("Tahrir St", "Cairo"));
            Console.WriteLine($"{standard.ShipmentType} Created");

            var express = new ExpressShipment("SH002", "Mobile Phone", 2m, 50m,
                new DeliveryAddress("Corniche Rd", "Alexandria"), extraFee: 30m);
            Console.WriteLine($"{express.ShipmentType} Created");

            var international = new InternationalShipment("SH003", "Documents", 8m, 150m,
                new DeliveryAddress("Hauptstrasse 5", "Berlin", "Germany"), customsFee: 80m);
            Console.WriteLine($"{international.ShipmentType} Created");

            Console.WriteLine();
            Console.WriteLine($"Total Shipments Created : {Shipment.GetTotalShipmentsCreated()}");
            Console.WriteLine();

            RunAssignment04(standard, express, international);

            DeliveryUtilities.PrintSystemTitle("Object Copying");

            Shipment shipment1 = standard;
            Shipment shipment2 = shipment1;

            Console.WriteLine($"Original Shipment  : {shipment1.TrackingCode}");
            Console.WriteLine($"Assigned Shipment  : {shipment2.TrackingCode}");
            Console.WriteLine();
            Console.WriteLine($"Same Object : {ReferenceEquals(shipment1, shipment2)}");
            Console.WriteLine();

            Shipment copiedShipment = shipment1.CopyShipment();
            Console.WriteLine($"Copied Shipment    : {copiedShipment.TrackingCode}");
            Console.WriteLine($"Same Object : {ReferenceEquals(shipment1, copiedShipment)}");
            Console.WriteLine();

            Console.WriteLine("Changing description through assigned shipment...");
            shipment2.Description = "Gaming Laptop";
            Console.WriteLine($"Original Description : {shipment1.Description}");
            Console.WriteLine($"Assigned Description : {shipment2.Description}");
            Console.WriteLine($"Copied Description   : {copiedShipment.Description}");
            Console.WriteLine();

            DeliveryUtilities.PrintSystemTitle("Shallow Copy", '-');

            Shipment shallowCopy = shipment1.ShallowCopy();
            DemonstrateAddressChange(shipment1, shallowCopy);

            shipment1.Destination.City = "Cairo";

            DeliveryUtilities.PrintSystemTitle("Deep Copy", '-');

            Shipment deepCopy = shipment1.DeepCopy();
            DemonstrateAddressChange(shipment1, deepCopy);

            DeliveryUtilities.PrintSystemTitle("Extension Methods");

            standard.UpdateTrackingStatus(ShipmentStatus.InTransit);
            Console.WriteLine();

            Console.WriteLine(standard.GetSummary());
            Console.WriteLine(express.GetSummary());
            Console.WriteLine(international.GetSummary());
            Console.WriteLine();
            Console.WriteLine($"{standard.TrackingCode} Is Delivered : {standard.IsDelivered()}");
            Console.WriteLine($"{international.TrackingCode} Is Delivered : {international.IsDelivered()}");
            Console.WriteLine();

            DeliveryUtilities.PrintSystemTitle("Tracking Status");

            standard.UpdateTrackingStatus(ShipmentStatus.OutForDelivery);
            Console.WriteLine(standard.GetTrackingStatus());
            Console.WriteLine();

            DeliveryUtilities.PrintSystemTitle("Static Utilities");
            DeliveryUtilities.PrintSystemTitle(symbol: '-');

            Console.WriteLine($"Total Shipments Created : {Shipment.GetTotalShipmentsCreated()}");
            Console.WriteLine();

            DeliveryUtilities.PrintSystemTitle("Partial Method");

            standard.UpdateTrackingStatus(ShipmentStatus.Delivered);
            Console.WriteLine($"{standard.TrackingCode} Is Delivered : {standard.IsDelivered()}");
        }

        static void DemonstrateAddressChange(Shipment original, Shipment copy)
        {
            Console.WriteLine($"Original Shipment Address : {original.Destination.City}");
            Console.WriteLine($"Copied Shipment Address   : {copy.Destination.City}");
            Console.WriteLine();

            Console.WriteLine("Changing copied shipment address...");
            copy.Destination.City = "Giza";
            Console.WriteLine();

            Console.WriteLine($"Original Shipment Address : {original.Destination.City}");
            Console.WriteLine($"Copied Shipment Address   : {copy.Destination.City}");
            Console.WriteLine();

            Console.WriteLine($"Same Shipment Object        : {ReferenceEquals(original, copy)}");
            Console.WriteLine($"Same DeliveryAddress Object : {ReferenceEquals(original.Destination, copy.Destination)}");
            Console.WriteLine();
        }

        static void RunAssignment04(StandardShipment standard, ExpressShipment express,
                                    InternationalShipment international)
        {
            express.UpdateStatus(ShipmentStatus.OutForDelivery);
            international.UpdateStatus(ShipmentStatus.Delivered);
            Console.WriteLine();

            var center = new DeliveryCenter("Delivery Center");
            center.AddShipment(standard);
            center.AddShipment(express);
            center.AddShipment(international);

            var report = new DeliveryReport();

            DeliveryUtilities.PrintSystemTitle(center.Name);
            center.PrintAllShipments();
            Console.WriteLine();

            DeliveryUtilities.PrintSystemTitle("Tracking Status");
            center.PrintTrackingStatuses();

            DeliveryUtilities.PrintSystemTitle("Insurance");
            foreach (Shipment shipment in center.Shipments)
            {
                if (shipment is IInsurable insurable)
                    report.PrintInsurance(insurable);
            }

            ITrackable[] trackables = { standard, express, international };
            DeliveryUtilities.PrintSystemTitle("Tracking Status (ITrackable[] array)");
            foreach (ITrackable t in trackables)
                report.PrintShipment(t);

            IInsurable[] insurables = { standard, express, international };
            DeliveryUtilities.PrintSystemTitle("Insurance (IInsurable[] array)");
            foreach (IInsurable i in insurables)
                report.PrintInsurance(i);

            DeliveryUtilities.PrintSeparator();
            Console.WriteLine();
            Console.WriteLine("Interface Polymorphism Demonstrated Successfully.");
            Console.WriteLine();
        }
    }
}

#endregion

