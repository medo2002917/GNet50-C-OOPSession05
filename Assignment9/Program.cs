namespace Assignment9
{
    #region Part 01 - Theoretical Questions

    /*
    Question 1 - Object Copying

    A) What happens when you assign one object variable to another object variable?

    Answer:
    Only the reference is copied, so both variables point to the same object.

    B) Does assigning one object to another create a new object? Explain.

    Answer:
    No. No new object is created on the heap. We only get a second reference,
    so a change made through one variable is visible through the other.

    C) What is the difference between copying an object and copying its reference?

    Answer:
    Copying an object creates a new object with the same data.
    Copying a reference creates another variable pointing to the same object.
    */

    /*
    Question 2 - Shallow Copy vs Deep Copy

    A) What is a Shallow Copy?

    Answer:
    A new object whose fields are copied from the original. Value-type fields
    copy their values, and reference-type fields copy only their references.

    B) What is a Deep Copy?

    Answer:
    A new object with its own copies of the nested objects,
    so the original and the copy are independent.

    C) What happens to reference-type members when a Shallow Copy is created?

    Answer:
    They are shared between the original and the copy.

    D) What happens to reference-type members when a Deep Copy is created?

    Answer:
    New objects are created for them. Immutable types such as string
    can safely be shared because they cannot be changed.

    E) Give one situation where Deep Copy would be safer than Shallow Copy.

    Answer:
    When we copy a shipment to edit its delivery address
    without changing the address of the original shipment.
    */

    /*
    Question 3 - Static Members

    A) What is a static field, and how is it different from an instance field?

    Answer:
    A static field belongs to the class and has one copy shared by all objects.
    Each object has its own copy of an instance field.

    B) What is a static method? Can it directly access instance members?

    Answer:
    A method that belongs to the class and is called using the class name.
    It cannot access instance members directly. It needs an object reference.

    C) What is a static constructor, and when is it executed?

    Answer:
    A constructor that initializes the class itself. It runs automatically,
    only once, before the first object is created or a static member is used.

    D) What is a static class? Can you create an object from it?

    Answer:
    A class that contains only static members.
    We cannot create objects from it or inherit from it.
    */

    /*
    Question 4 - Extension Methods

    A) What is an Extension Method?

    Answer:
    A static method that can be called as if it were an instance method
    of an existing type, without modifying that type.

    B) What keyword must be used in the first parameter?

    Answer:
    this.

    C) Where must an extension method be declared?

    Answer:
    Inside a static, non-generic, non-nested class.

    D) Can an extension method access private members of the class it extends?

    Answer:
    No. It can only use the members that are accessible from outside the class.
    */

    /*
    Question 5 - Partial Classes and Partial Methods

    A) What is a Partial Class?

    Answer:
    A class whose definition is split into multiple parts.
    The compiler combines them into one class.

    B) Why would a developer split one class into multiple files?

    Answer:
    To organize large classes, to separate generated code from our code,
    and to let team members work on different parts.

    C) What is a Partial Method?

    Answer:
    A method declared in one part of a partial class
    and implemented (optionally, in this form) in another part.

    D) What happens if a declared partial method has no implementation?

    Answer:
    The compiler removes the declaration and all calls to it.
    This applies to partial void methods with no access modifier.
    */

    #endregion

    #region DeliveryAddress

    // Changed from struct to class, so a shallow copy can share the same object.
    public class DeliveryAddress
    {
        public string City;
        public string Street;
        public int BuildingNumber;

        public DeliveryAddress() : this("Unknown", "Unknown", 0)
        {
        }

        public DeliveryAddress(string city, string street, int buildingNumber)
        {
            City = city;
            Street = street;
            BuildingNumber = buildingNumber;
        }

        public DeliveryAddress Copy()
        {
            return new DeliveryAddress(City, Street, BuildingNumber);
        }

        public string GetFullAddress()
        {
            return $"{BuildingNumber} {Street}, {City}";
        }
    }

    #endregion

    #region Part 02 - Interfaces

    public interface ITrackable
    {
        string GetTrackingStatus();
    }

    public interface IInsurable
    {
        decimal CalculateInsurance();
    }

    #endregion

    #region Shipment Types

    public class StandardShipment : Shipment, ITrackable, IInsurable
    {
        public StandardShipment(string trackingCode, string description,
                                decimal weight, decimal deliveryFee,
                                DeliveryAddress destination)
            : base(trackingCode, description, weight, deliveryFee, destination)
        {
            TrackingStatus = "In Transit";
        }

        public override decimal EstimatedCost
        {
            get { return DeliveryFee + Weight * 5; }
        }

        public decimal CalculateInsurance()
        {
            return EstimatedCost * 0.05m;
        }

        public override void PrintShipment()
        {
            Console.WriteLine("Standard Shipment");
            Console.WriteLine($"Tracking Code: {TrackingCode}");
            Console.WriteLine($"Description: {Description}");
            Console.WriteLine($"Weight: {Weight} KG");
            Console.WriteLine($"Delivery Fee: {DeliveryFee} EGP");
            Console.WriteLine($"Destination: {Destination.GetFullAddress()}");
            Console.WriteLine($"Estimated Cost: {EstimatedCost} EGP");
        }
    }

    public class ExpressShipment : Shipment, ITrackable, IInsurable
    {
        private decimal _extraFee;

        public decimal ExtraFee
        {
            get { return _extraFee; }
            set
            {
                if (value >= 0)
                {
                    _extraFee = value;
                }
            }
        }

        public override decimal EstimatedCost
        {
            get { return DeliveryFee + Weight * 5 + ExtraFee; }
        }

        public ExpressShipment(string trackingCode, string description,
                               decimal weight, decimal deliveryFee,
                               DeliveryAddress destination, decimal extraFee)
            : base(trackingCode, description, weight, deliveryFee, destination)
        {
            ExtraFee = extraFee;
            TrackingStatus = "Out For Delivery";
        }

        public decimal CalculateInsurance()
        {
            return EstimatedCost * 0.08m;
        }

        public override void PrintShipment()
        {
            Console.WriteLine("Express Shipment");
            Console.WriteLine($"Tracking Code: {TrackingCode}");
            Console.WriteLine($"Description: {Description}");
            Console.WriteLine($"Weight: {Weight} KG");
            Console.WriteLine($"Delivery Fee: {DeliveryFee} EGP");
            Console.WriteLine($"Destination: {Destination.GetFullAddress()}");
            Console.WriteLine($"Estimated Cost: {EstimatedCost} EGP");
            Console.WriteLine($"Extra Fee: {ExtraFee} EGP");
        }
    }

    public class InternationalShipment : Shipment, ITrackable, IInsurable
    {
        private string _destinationCountry = "Unknown";
        private decimal _customsFee;

        public string DestinationCountry
        {
            get { return _destinationCountry; }
            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                {
                    _destinationCountry = value;
                }
            }
        }

        public decimal CustomsFee
        {
            get { return _customsFee; }
            set
            {
                if (value >= 0)
                {
                    _customsFee = value;
                }
            }
        }

        public override decimal EstimatedCost
        {
            get { return DeliveryFee + Weight * 5 + CustomsFee; }
        }

        public InternationalShipment(string trackingCode, string description,
                                      decimal weight, decimal deliveryFee,
                                      DeliveryAddress destination,
                                      string destinationCountry, decimal customsFee)
            : base(trackingCode, description, weight, deliveryFee, destination)
        {
            DestinationCountry = destinationCountry;
            CustomsFee = customsFee;
            TrackingStatus = "Delivered";
        }

        public virtual void GenerateCustomsReport()
        {
            Console.WriteLine($"Customs Report: {TrackingCode}, {DestinationCountry}, {CustomsFee} EGP");
        }

        public decimal CalculateInsurance()
        {
            return EstimatedCost * 0.12m;
        }

        public override void PrintShipment()
        {
            Console.WriteLine("International Shipment");
            Console.WriteLine($"Tracking Code: {TrackingCode}");
            Console.WriteLine($"Description: {Description}");
            Console.WriteLine($"Weight: {Weight} KG");
            Console.WriteLine($"Delivery Fee: {DeliveryFee} EGP");
            Console.WriteLine($"Destination: {Destination.GetFullAddress()}");
            Console.WriteLine($"Estimated Cost: {EstimatedCost} EGP");
            Console.WriteLine($"Destination Country: {DestinationCountry}");
            Console.WriteLine($"Customs Fee: {CustomsFee} EGP");
        }
    }

    #endregion
    #region Driver

    public class Driver
    {
        public int DriverId { get; set; }
        public string FullName { get; set; }
        public string PhoneNumber { get; set; }

        public Driver(int driverId, string fullName, string phoneNumber)
        {
            DriverId = driverId;
            FullName = fullName;
            PhoneNumber = phoneNumber;
        }
    }

    #endregion

    #region DeliveryCenter

    public class DeliveryCenter
    {
        private Shipment?[] _shipments;
        public string CenterName { get; set; }
        public Driver? Driver { get; set; }

        public DeliveryCenter(string centerName)
        {
            CenterName = centerName;
            _shipments = new Shipment?[20];
        }

        public Shipment? this[int index]
        {
            get
            {
                if (index >= 0 && index < _shipments.Length)
                    return _shipments[index];

                return null;
            }
            set
            {
                if (index >= 0 && index < _shipments.Length)
                    _shipments[index] = value;
            }
        }

        public Shipment? this[string trackingCode]
        {
            get
            {
                for (int i = 0; i < _shipments.Length; i++)
                {
                    Shipment? shipment = _shipments[i];
                    if (shipment != null && shipment.TrackingCode == trackingCode)
                        return shipment;
                }
                return null;
            }
        }

        public bool AddShipment(Shipment shipment)
        {
            if (shipment == null)
                return false;

            for (int i = 0; i < _shipments.Length; i++)
            {
                if (_shipments[i] == null)
                {
                    _shipments[i] = shipment;
                    return true;
                }
            }
            return false;
        }

        public bool RemoveShipment(string trackingCode)
        {
            for (int i = 0; i < _shipments.Length; i++)
            {
                Shipment? shipment = _shipments[i];
                if (shipment != null && shipment.TrackingCode == trackingCode)
                {
                    _shipments[i] = null;
                    return true;
                }
            }
            return false;
        }

        public void PrintTrackingStatuses()
        {
            for (int i = 0; i < _shipments.Length; i++)
            {
                Shipment? shipment = _shipments[i];

                if (shipment is ITrackable)
                {
                    ITrackable trackable = (ITrackable)shipment;
                    Console.WriteLine(trackable.GetTrackingStatus());
                }
            }
        }

        public void PrintAllShipments()
        {
            Console.WriteLine($"\nDelivery Center: {CenterName}");
            if (Driver != null)
                Console.WriteLine($"Driver: {Driver.FullName}");

            for (int i = 0; i < _shipments.Length; i++)
            {
                Shipment? shipment = _shipments[i];
                if (shipment != null)
                {
                    shipment.PrintShipment();
                    DeliveryUtilities.PrintSeparator('-');
                }
            }
        }
    }

    #endregion

    #region DeliveryReport

    public static class DeliveryReport
    {
        public static void PrintShipment(ITrackable shipment)
        {
            Console.WriteLine(shipment.GetTrackingStatus());
        }

        public static void PrintInsurance(IInsurable shipment)
        {
            Console.WriteLine($"{shipment.GetType().Name} Insurance: {shipment.CalculateInsurance():F2} EGP");
        }
    }

    #endregion

    #region DeliveryHelper

    public static class DeliveryHelper
    {
        public static void PrintShipmentDetails(Shipment shipment)
        {
            shipment.PrintShipment();
        }
    }

    #endregion
    #region Sealed Class

    public sealed class CompletedShipment : Shipment, ITrackable, IInsurable
    {
        public CompletedShipment(string trackingCode, string description,
                                 decimal weight, decimal deliveryFee,
                                 DeliveryAddress destination)
            : base(trackingCode, description, weight, deliveryFee, destination)
        {
            TrackingStatus = "Delivered";
        }

        public override decimal EstimatedCost
        {
            get { return DeliveryFee + Weight * 5; }
        }

        public decimal CalculateInsurance()
        {
            // Use the original basic shipment cost and the standard insurance rate.
            return EstimatedCost * 0.05m;
        }

        public override void PrintShipment()
        {
            Console.WriteLine("Completed Shipment");
            Console.WriteLine($"Tracking Code: {TrackingCode}");
            Console.WriteLine($"Description: {Description}");
            Console.WriteLine($"Weight: {Weight} KG");
            Console.WriteLine($"Delivery Fee: {DeliveryFee} EGP");
            Console.WriteLine($"Destination: {Destination.GetFullAddress()}");
            Console.WriteLine($"Estimated Cost: {EstimatedCost} EGP");
        }
    }

    // class NewShipment : CompletedShipment { }
    // Compile-time error: CompletedShipment is sealed.

    #endregion

    #region Sealed Method

    public class PriorityInternationalShipment : InternationalShipment
    {
        public PriorityInternationalShipment(string trackingCode, string description,
                                             decimal weight, decimal deliveryFee,
                                             DeliveryAddress destination,
                                             string destinationCountry, decimal customsFee)
            : base(trackingCode, description, weight, deliveryFee,
                   destination, destinationCountry, customsFee)
        {
        }

        public override void PrintShipment()
        {
            Console.WriteLine("Priority Shipment");
            base.PrintShipment();
        }

        public sealed override void GenerateCustomsReport()
        {
            Console.WriteLine("Priority Customs Report");
            base.GenerateCustomsReport();
        }
    }

    // A class can inherit PriorityInternationalShipment, but it cannot
    // override GenerateCustomsReport() again because it is sealed.

    #endregion
    #region Static Class - DeliveryUtilities

    public static class DeliveryUtilities
    {
        public static void PrintSeparator(char symbol = '=')
        {
            Console.WriteLine(new string(symbol, 42));
        }

        public static void PrintTitle(string title, char symbol = '=')
        {
            Console.WriteLine();
            PrintSeparator(symbol);
            Console.WriteLine(title);
            PrintSeparator(symbol);
            Console.WriteLine();
        }

        public static void PrintSystemTitle()
        {
            PrintTitle("Smart Delivery Management System");
        }
    }

    #endregion

    #region Extension Methods

    public static class ShipmentExtensions
    {
        public static string GetSummary(this Shipment shipment)
        {
            string type = shipment.GetType().Name.Replace("Shipment", "");
            return $"{shipment.TrackingCode} | {type} | {shipment.Weight} KG | {shipment.TrackingStatus}";
        }

        public static bool IsDelivered(this Shipment shipment)
        {
            return shipment.TrackingStatus == "Delivered";
        }
    }

    #endregion

    #region Class Relationships

    // Inheritance: StandardShipment, ExpressShipment and InternationalShipment IS-A Shipment.
    // Aggregation: Driver is created outside DeliveryCenter and assigned to it.
    // Association: Shipment HAS-A DeliveryAddress object (reference type).

    #endregion

    #region Main

    internal class Program
    {
        static void Main(string[] args)
        {
            DeliveryUtilities.PrintSystemTitle();

            // First use of Shipment runs the static constructor automatically.
            Shipment.GetTotalShipmentsCreated();

            DeliveryUtilities.PrintTitle("Creating Shipments...");

            string centerName;
            do
            {
                Console.Write("Enter Delivery Center Name: ");
                centerName = Console.ReadLine() ?? "";
            } while (string.IsNullOrWhiteSpace(centerName));

            Driver driver = new Driver(1, "Ahmed Mohamed", "01000000000");
            DeliveryCenter center = new DeliveryCenter(centerName);
            center.Driver = driver;

            Shipment[] shipments = new Shipment[3];

            for (int i = 0; i < 3; i++)
            {
                if (i == 0)
                    Console.WriteLine("\nEnter Standard Shipment Data");
                else if (i == 1)
                    Console.WriteLine("\nEnter Express Shipment Data");
                else
                    Console.WriteLine("\nEnter International Shipment Data");

                string trackingCode, description, city, street;
                decimal weight, deliveryFee;
                int buildingNumber;
                bool isValid;

                do
                {
                    Console.Write("Tracking Code: ");
                    trackingCode = Console.ReadLine() ?? "";
                } while (string.IsNullOrWhiteSpace(trackingCode));

                do
                {
                    Console.Write("Description: ");
                    description = Console.ReadLine() ?? "";
                } while (string.IsNullOrWhiteSpace(description));

                do
                {
                    Console.Write("Weight: ");
                    isValid = decimal.TryParse(Console.ReadLine(), out weight);
                } while (!isValid || weight <= 0);

                do
                {
                    Console.Write("Delivery Fee: ");
                    isValid = decimal.TryParse(Console.ReadLine(), out deliveryFee);
                } while (!isValid || deliveryFee <= 0);

                do
                {
                    Console.Write("City: ");
                    city = Console.ReadLine() ?? "";
                } while (string.IsNullOrWhiteSpace(city));

                do
                {
                    Console.Write("Street: ");
                    street = Console.ReadLine() ?? "";
                } while (string.IsNullOrWhiteSpace(street));

                do
                {
                    Console.Write("Building Number: ");
                    isValid = int.TryParse(Console.ReadLine(), out buildingNumber);
                } while (!isValid || buildingNumber <= 0);

                DeliveryAddress address = new DeliveryAddress(city, street, buildingNumber);
                Shipment shipment;

                if (i == 0)
                {
                    shipment = new StandardShipment(trackingCode, description,
                                                   weight, deliveryFee, address);
                }
                else if (i == 1)
                {
                    decimal extraFee;
                    do
                    {
                        Console.Write("Extra Fee: ");
                        isValid = decimal.TryParse(Console.ReadLine(), out extraFee);
                    } while (!isValid || extraFee < 0);

                    shipment = new ExpressShipment(trackingCode, description,
                                                  weight, deliveryFee, address, extraFee);
                }
                else
                {
                    string country;
                    decimal customsFee;
                    do
                    {
                        Console.Write("Destination Country: ");
                        country = Console.ReadLine() ?? "";
                    } while (string.IsNullOrWhiteSpace(country));

                    do
                    {
                        Console.Write("Customs Fee: ");
                        isValid = decimal.TryParse(Console.ReadLine(), out customsFee);
                    } while (!isValid || customsFee < 0);

                    shipment = new InternationalShipment(trackingCode, description,
                                weight, deliveryFee, address, country, customsFee);
                }

                shipments[i] = shipment;

                if (center.AddShipment(shipment))
                    Console.WriteLine("Shipment Added Successfully.");
                else
                    Console.WriteLine("Shipment could not be added.");
            }

            Console.WriteLine();
            for (int i = 0; i < shipments.Length; i++)
            {
                string type = shipments[i].GetType().Name.Replace("Shipment", "");
                Console.WriteLine($"{type} Shipment Created");
            }

            Console.WriteLine($"\nTotal Shipments Created : {Shipment.GetTotalShipmentsCreated()}");

            #region Object Copying

            DeliveryUtilities.PrintTitle("Object Copying");

            Shipment shipment1 = shipments[0];
            Shipment shipment2 = shipment1;

            Console.WriteLine($"Original Shipment : {shipment1.TrackingCode}");
            Console.WriteLine($"Assigned Shipment : {shipment2.TrackingCode}");
            Console.WriteLine($"\nSame Object : {ReferenceEquals(shipment1, shipment2)}");

            Shipment actualCopy = shipment1.CopyShipment();
            Console.WriteLine($"Same Object After CopyShipment() : {ReferenceEquals(shipment1, actualCopy)}");

            #endregion

            #region Shallow Copy

            DeliveryUtilities.PrintTitle("Shallow Copy", '-');

            string originalCity = shipment1.Destination.City;
            Shipment shallow = shipment1.ShallowCopy();
            PrintAddresses(shipment1, shallow);

            Console.WriteLine("\nChanging copied shipment address...\n");
            shallow.Destination.City = "Giza";
            PrintAddresses(shipment1, shallow);

            Console.WriteLine($"\nSame DeliveryAddress Object : {ReferenceEquals(shipment1.Destination, shallow.Destination)}");

            // Restore the city, because the original shares this address object.
            shipment1.Destination.City = originalCity;

            #endregion

            #region Deep Copy

            DeliveryUtilities.PrintTitle("Deep Copy", '-');

            Shipment deep = shipment1.DeepCopy();
            PrintAddresses(shipment1, deep);

            Console.WriteLine("\nChanging copied shipment address...\n");
            deep.Destination.City = "Giza";
            PrintAddresses(shipment1, deep);

            Console.WriteLine($"\nSame DeliveryAddress Object : {ReferenceEquals(shipment1.Destination, deep.Destination)}");

            #endregion

            #region Extension Methods

            DeliveryUtilities.PrintTitle("Extension Methods");

            for (int i = 0; i < shipments.Length; i++)
                Console.WriteLine(shipments[i].GetSummary());

            Console.WriteLine();
            Console.WriteLine($"{shipments[0].TrackingCode} Is Delivered : {shipments[0].IsDelivered()}");
            Console.WriteLine($"{shipments[2].TrackingCode} Is Delivered : {shipments[2].IsDelivered()}");

            #endregion

            #region Tracking, Static Utilities and Partial Method

            DeliveryUtilities.PrintTitle("Tracking Status");
            shipments[0].UpdateTrackingStatus("Out For Delivery");

            DeliveryUtilities.PrintTitle("Static Utilities");
            DeliveryUtilities.PrintTitle("Delivery Center", '-');
            Console.WriteLine($"Total Shipments Created : {Shipment.GetTotalShipmentsCreated()}");

            DeliveryUtilities.PrintTitle("Partial Method");
            shipments[0].UpdateTrackingStatus("Delivered");

            #endregion

            DeliveryUtilities.PrintTitle("Previous Assignment Features");

            #region Print All Shipments

            center.PrintAllShipments();

            #endregion

            #region Tracking Status and Insurance

            Console.WriteLine("\nTracking Status");
            center.PrintTrackingStatuses();

            Console.WriteLine("\nInsurance");
            for (int i = 0; i < shipments.Length; i++)
            {
                DeliveryReport.PrintInsurance((IInsurable)shipments[i]);
            }

            #endregion

            #region Interface Polymorphism

            ITrackable[] trackableShipments = new ITrackable[3];
            IInsurable[] insurableShipments = new IInsurable[3];

            for (int i = 0; i < shipments.Length; i++)
            {
                trackableShipments[i] = (ITrackable)shipments[i];
                insurableShipments[i] = (IInsurable)shipments[i];
            }

            Console.WriteLine("\nTracking Status Using ITrackable[]");
            foreach (ITrackable shipment in trackableShipments)
            {
                DeliveryReport.PrintShipment(shipment);
            }

            Console.WriteLine("\nInsurance Using IInsurable[]");
            foreach (IInsurable shipment in insurableShipments)
            {
                DeliveryReport.PrintInsurance(shipment);
            }

            Console.WriteLine("Interface Polymorphism Demonstrated Successfully.");

            #endregion

            #region DeliveryHelper

            Console.WriteLine("\nPrinting Using DeliveryHelper...");
            for (int i = 0; i < shipments.Length; i++)
            {
                DeliveryHelper.PrintShipmentDetails(shipments[i]);
                DeliveryUtilities.PrintSeparator('-');
            }

            #endregion

            #region Method Overloading

            Console.WriteLine("\nUpdating Weight...");
            Console.WriteLine($"Original Weight: {shipments[0].Weight} KG");

            shipments[0].UpdateWeight(5);
            Console.WriteLine($"Updated Weight: {shipments[0].Weight} KG");

            shipments[0].UpdateWeight(5, 0.5m);
            Console.WriteLine($"Updated Weight After Packing: {shipments[0].Weight} KG");

            #endregion

            #region Dynamic Binding Using Shipment Array

            Console.WriteLine("\nPrinting Using Shipment[]...");
            for (int i = 0; i < shipments.Length; i++)
            {
                shipments[i].PrintShipment();
                DeliveryUtilities.PrintSeparator('-');
            }

            #endregion

            #region Sealed Class and Sealed Method

            CompletedShipment completed = new CompletedShipment(
                "SH004", "Book", 1, 50, new DeliveryAddress("Cairo", "Tahrir Street", 15));
            completed.PrintShipment();

            PriorityInternationalShipment priority = new PriorityInternationalShipment(
                "SH005", "Camera", 2, 100,
                new DeliveryAddress("Berlin", "Main Street", 10), "Germany", 50);
            priority.GenerateCustomsReport();

            #endregion

            #region Search and Remove (Previous Assignment)

            Console.Write("\nEnter Tracking Code to Search: ");
            string searchCode = Console.ReadLine() ?? "";
            Shipment? foundShipment = center[searchCode];

            if (foundShipment != null)
                foundShipment.PrintShipment();
            else
                Console.WriteLine("Shipment not found.");

            Console.Write("\nEnter Tracking Code to Remove: ");
            string removeCode = Console.ReadLine() ?? "";

            if (center.RemoveShipment(removeCode))
                Console.WriteLine("Shipment Removed Successfully.");
            else
                Console.WriteLine("Shipment not found.");

            Console.WriteLine("\nRemaining Shipments");
            center.PrintAllShipments();

            #endregion

            #region Address Copy Test

            DeliveryAddress address1 = new DeliveryAddress("Cairo", "Tahrir Street", 15);
            DeliveryAddress address2 = address1.Copy();
            address2.Street = "Makram Ebeid Street";
            address2.BuildingNumber = 20;

            Console.WriteLine("\nAddress Copy Test");
            Console.WriteLine($"Original Address: {address1.GetFullAddress()}");
            Console.WriteLine($"Copied Address: {address2.GetFullAddress()}");

            #endregion

            DeliveryUtilities.PrintTitle("Assignment Completed");
        }

        private static void PrintAddresses(Shipment original, Shipment copy)
        {
            Console.WriteLine($"Original Shipment Address : {original.Destination.City}");
            Console.WriteLine($"Copied Shipment Address   : {copy.Destination.City}");
        }
    }

    #endregion
}
