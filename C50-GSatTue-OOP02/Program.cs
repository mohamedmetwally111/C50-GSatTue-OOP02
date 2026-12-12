namespace C50_GSatTue_OOP02
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Enter Delivery Center Name: ");
            string centerName = Console.ReadLine();

            DeliveryCenter center = new DeliveryCenter(centerName);

            Console.WriteLine("\nStandard Shipment");

            Console.Write("Tracking Code: ");
            string standardCode = Console.ReadLine();

            Console.Write("Description: ");
            string standardDescription = Console.ReadLine();

            Console.Write("Weight: ");
            decimal standardWeight = decimal.Parse(Console.ReadLine());

            Console.Write("Delivery Fee: ");
            decimal standardFee = decimal.Parse(Console.ReadLine());

            Console.Write("City: ");
            string standardCity = Console.ReadLine();

            Console.Write("Street: ");
            string standardStreet = Console.ReadLine();

            Console.Write("Building Number: ");
            int standardBuilding = int.Parse(Console.ReadLine());

            DeliveryAddress standardAddress =
                new DeliveryAddress(
                    standardCity,
                    standardStreet,
                    standardBuilding
                );

            StandardShipment standard = new StandardShipment(
                standardCode,
                standardDescription,
                standardWeight,
                standardFee,
                standardAddress
            );

            Console.WriteLine("\nExpress Shipment");

            Console.Write("Tracking Code: ");
            string expressCode = Console.ReadLine();

            Console.Write("Description: ");
            string expressDescription = Console.ReadLine();

            Console.Write("Weight: ");
            decimal expressWeight = decimal.Parse(Console.ReadLine());

            Console.Write("Delivery Fee: ");
            decimal expressFee = decimal.Parse(Console.ReadLine());

            Console.Write("City: ");
            string expressCity = Console.ReadLine();

            Console.Write("Street: ");
            string expressStreet = Console.ReadLine();

            Console.Write("Building Number: ");
            int expressBuilding = int.Parse(Console.ReadLine());

            Console.Write("Extra Fee: ");
            decimal extraFee = decimal.Parse(Console.ReadLine());

            DeliveryAddress expressAddress =
                new DeliveryAddress(
                    expressCity,
                    expressStreet,
                    expressBuilding
                );

            ExpressShipment express = new ExpressShipment(
                expressCode,
                expressDescription,
                expressWeight,
                expressFee,
                expressAddress,
                extraFee
            );

            Console.WriteLine("\nInternational Shipment");

            Console.Write("Tracking Code: ");
            string internationalCode = Console.ReadLine();

            Console.Write("Description: ");
            string internationalDescription = Console.ReadLine();

            Console.Write("Weight: ");
            decimal internationalWeight = decimal.Parse(Console.ReadLine());

            Console.Write("Delivery Fee: ");
            decimal internationalFee = decimal.Parse(Console.ReadLine());

            Console.Write("City: ");
            string internationalCity = Console.ReadLine();

            Console.Write("Street: ");
            string internationalStreet = Console.ReadLine();

            Console.Write("Building Number: ");
            int internationalBuilding = int.Parse(Console.ReadLine());

            Console.Write("Destination Country: ");
            string country = Console.ReadLine();

            Console.Write("Customs Fee: ");
            decimal customsFee = decimal.Parse(Console.ReadLine());

            DeliveryAddress internationalAddress =
                new DeliveryAddress(
                    internationalCity,
                    internationalStreet,
                    internationalBuilding
                );

            InternationalShipment international =
                new InternationalShipment(
                    internationalCode,
                    internationalDescription,
                    internationalWeight,
                    internationalFee,
                    internationalAddress,
                    country,
                    customsFee
                );

            Console.WriteLine();

            if (center.AddShipment(standard))
                Console.WriteLine("Shipment Added Successfully.");

            if (center.AddShipment(express))
                Console.WriteLine("Shipment Added Successfully.");

            if (center.AddShipment(international))
                Console.WriteLine("Shipment Added Successfully.");

            Console.WriteLine("\n========================================");
            Console.WriteLine($"Delivery Center : {center.CenterName}");
            Console.WriteLine("========================================");

            center.PrintAllShipments();

            Console.WriteLine("\n--- Search Shipment ---");

            Console.Write("Enter Tracking Code to Search: ");
            string searchCode = Console.ReadLine();

            Shipment foundShipment = center[searchCode];

            if (foundShipment != null)
            {
                Console.WriteLine("\nShipment Found:");
                foundShipment.PrintShipment();
            }
            else
            {
                Console.WriteLine("Shipment Not Found");
            }

            Console.WriteLine("\n--- Remove Shipment ---");

            Console.Write("Enter Tracking Code to Remove: ");
            string removeCode = Console.ReadLine();

            bool removed = center.RemoveShipment(removeCode);

            if (removed)
                Console.WriteLine("\nShipment Removed Successfully.");
            else
                Console.WriteLine("\nShipment Not Found.");

            Console.WriteLine("\n========================================");
            Console.WriteLine("Remaining Shipments");
            Console.WriteLine("========================================");

            center.PrintAllShipments();

            Console.ReadKey();

        }
    }
}
