
using Assignment01S01;
internal class Program
{
    static void Main(string[] args)

    {

        // Part 01: Theoretical Questions

        #region q1
        // a. Since DeliveryAddress is a struct (Value Type),
        // copying it creates an independent copy.
        // Modifying the copied variable does not affect the original.

        // b. Since Customer is a class (Reference Type),
        // copying it copies the reference, not the object itself.
        // Both variables refer to the same object.
        #endregion

        #region q2
        // a.
        // 1. All fields are public.
        // 2. There is no data validation.
        // 3. There is no data protection or control.

        // b. Private fields hide the data.
        // Public properties provide controlled access
        // and allow validation.
        #endregion

        // Part 02: Practical

        #region Q1 - Struct Copy

        DeliveryAddress a1 =
            new DeliveryAddress("New York", "5th Avenue", 123);

        DeliveryAddress a2 = a1;

        a2.city = "Chicago";

        Console.WriteLine("Original: " + a1.GetFullAddress());
        Console.WriteLine("Copy: " + a2.GetFullAddress());

        #endregion

        #region Q6 - Main

        DeliveryCenter center = new DeliveryCenter();

        for (int i = 0; i < 3; i++)
        {
            Console.WriteLine("Enter Tracking Code:");
            string code = Console.ReadLine();

            Console.WriteLine("Enter Description:");
            string description = Console.ReadLine();

            Console.WriteLine("Enter Weight:");
            double weight = double.Parse(Console.ReadLine());

            Console.WriteLine("Enter Delivery Fee:");
            decimal fee = decimal.Parse(Console.ReadLine());

            Console.WriteLine("Enter City:");
            string city = Console.ReadLine();

            Console.WriteLine("Enter Street:");
            string street = Console.ReadLine();

            Console.WriteLine("Enter Building Number:");
            int building = int.Parse(Console.ReadLine());

            DeliveryAddress address =
                new DeliveryAddress(city, street, building);

            Shipment shipment =
                new Shipment(code, description, weight, fee, address);

            bool added = center.AddShipment(shipment);

            if (added)
                Console.WriteLine("Added Successfully");
            else
                Console.WriteLine("Center is Full");
        }

        // Print 3 Shipments

        for (int i = 0; i < 3; i++)
        {
            Console.WriteLine("Shipment " + (i + 1));
            center[i].PrintShipment();
        }

        // Search by Tracking Code

        Console.WriteLine("Enter Tracking Code to Search:");
        string searchCode = Console.ReadLine();

        Shipment foundShipment = center[searchCode];

        if (!string.IsNullOrWhiteSpace(foundShipment.TrackingCode))
        {
            foundShipment.PrintShipment();
        }
        else
        {
            Console.WriteLine("Shipment not found.");
        }

        #endregion
    }
}

