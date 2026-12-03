
using System;

namespace Assignment01S01
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Part 01: Theoretical Questions

            #region Q1
            // a. DeliveryAddress is a struct (Value Type).
            // Copying it creates an independent copy.

            // b. Customer is a class (Reference Type).
            // Copying it copies the reference.
            #endregion

            #region Q2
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

            Console.WriteLine("Original Address:");
            Console.WriteLine(a1.GetFullAddress());

            Console.WriteLine("Copied Address:");
            Console.WriteLine(a2.GetFullAddress());

            #endregion

            #region Q6 - Main

            DeliveryCenter center = new DeliveryCenter();

            for (int i = 0; i < 3; i++)
            {
                Console.WriteLine($"\nEnter Shipment {i + 1} Data:");

                // Tracking Code
                string code;

                do
                {
                    Console.WriteLine("Enter Tracking Code:");
                    code = Console.ReadLine();

                    if (string.IsNullOrWhiteSpace(code))
                        Console.WriteLine("Tracking Code cannot be empty.");

                } while (string.IsNullOrWhiteSpace(code));


                // Description
                string description;

                do
                {
                    Console.WriteLine("Enter Description:");
                    description = Console.ReadLine();

                    if (string.IsNullOrWhiteSpace(description))
                        Console.WriteLine("Description cannot be empty.");

                } while (string.IsNullOrWhiteSpace(description));


                // Weight
                double weight;
                bool validWeight;

                do
                {
                    Console.WriteLine("Enter Weight:");
                    validWeight = double.TryParse(
                        Console.ReadLine(), out weight);

                    if (!validWeight || weight <= 0)
                        Console.WriteLine("Enter a valid weight greater than 0.");

                } while (!validWeight || weight <= 0);


                // Delivery Fee
                decimal fee;
                bool validFee;

                do
                {
                    Console.WriteLine("Enter Delivery Fee:");
                    validFee = decimal.TryParse(
                        Console.ReadLine(), out fee);

                    if (!validFee || fee <= 0)
                        Console.WriteLine("Enter a valid fee greater than 0.");

                } while (!validFee || fee <= 0);


                // City
                string city;

                do
                {
                    Console.WriteLine("Enter City:");
                    city = Console.ReadLine();

                    if (string.IsNullOrWhiteSpace(city))
                        Console.WriteLine("City cannot be empty.");

                } while (string.IsNullOrWhiteSpace(city));


                // Street
                string street;

                do
                {
                    Console.WriteLine("Enter Street:");
                    street = Console.ReadLine();

                    if (string.IsNullOrWhiteSpace(street))
                        Console.WriteLine("Street cannot be empty.");

                } while (string.IsNullOrWhiteSpace(street));


                // Building Number
                int building;
                bool validBuilding;

                do
                {
                    Console.WriteLine("Enter Building Number:");
                    validBuilding = int.TryParse(
                        Console.ReadLine(), out building);

                    if (!validBuilding || building <= 0)
                        Console.WriteLine("Enter a valid building number.");

                } while (!validBuilding || building <= 0);


                // Create Address
                DeliveryAddress address =
                    new DeliveryAddress(city, street, building);


                // Create Shipment
                Shipment shipment =
                    new Shipment(code, description, weight, fee, address);


                // Add Shipment
                bool added = center.AddShipment(shipment);

                if (added)
                    Console.WriteLine("Added Successfully");
                else
                    Console.WriteLine("Center is Full");
            }


            // Print Shipments
            Console.WriteLine("\nAll Shipments:");

            for (int i = 0; i < 3; i++)
            {
                Console.WriteLine($"\nShipment {i + 1}:");
                center[i].PrintShipment();
            }


            // Search Shipment
            Console.WriteLine("\nEnter Tracking Code to Search:");
            string searchCode = Console.ReadLine();

            Shipment foundShipment = center[searchCode];

            if (!string.IsNullOrWhiteSpace(foundShipment.TrackingCode))
            {
                Console.WriteLine("\nShipment Found:");
                foundShipment.PrintShipment();
            }
            else
            {
                Console.WriteLine("Shipment not found.");
            }

            #endregion
        }
    }
}

