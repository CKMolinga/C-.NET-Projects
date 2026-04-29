using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assign04_W24
{
    internal class Program
    {
        static void Main(string[] args)
        {
            DealershipService service = new DealershipService(); // Instantiate DealershipService class

            while (true)
            {
                Console.WriteLine("Welcome to the Car Dealership Console Application");
                Console.WriteLine("1. Add Vehicle");
                Console.WriteLine("2. List Available Vehicles");
                Console.WriteLine("3. Search Vehicles");
                Console.WriteLine("4. Manage Sales");
                Console.WriteLine("5. Exit");
                Console.WriteLine("Please enter your choice:");

                int choice;
                if (!int.TryParse(Console.ReadLine(), out choice))
                {
                    Console.WriteLine("Invalid input. Please enter a number.");
                    continue;
                }

                switch (choice)
                {
                    case 1:
                        AddVehicle(service);
                        break;
                    case 2:
                        service.ListAvailableVehicles();
                        break;
                    case 3:
                        SearchVehicles(service);
                        break;
                    case 4:
                        service.ManageSales();
                        break;
                    case 5:
                        Console.WriteLine("Exiting the program. Be excellent to each other.");
                        return;
                    default:
                        Console.WriteLine("Strange things are afoot at the Circle K. Please select a valid option.");
                        break;
                }
            }
        }

        static void AddVehicle(DealershipService service)
        {
            // Implement logic to add a vehicle to the inventory
            Console.WriteLine("Adding a new vehicle...");

            // Menu to select vehicle type
            Console.WriteLine("Select Vehicle Type:");
            Console.WriteLine("1. Car");
            Console.WriteLine("2. Truck");
            Console.WriteLine("3. SUV");

            // Parse user input for vehicle type and validate
            if (!int.TryParse(Console.ReadLine(), out int vehicleType) || vehicleType < 1 || vehicleType > 3)
            {
                Console.WriteLine("Invalid input. Please enter a number between 1 and 3.");
                return;
            }

            // Get common vehicle details (make, model, year, price) from user input

            Console.WriteLine("Enter Make:");
            string make = Console.ReadLine();
            Console.WriteLine("Enter Model:");
            string model = Console.ReadLine();

            int year;
            Console.Write("Enter Year: ");
            while (!int.TryParse(Console.ReadLine(), out year))
            {
                Console.Write("Invalid input. Enter a valid year: ");
            }

            decimal price;
            Console.Write("Enter Price: ");
            while (!decimal.TryParse(Console.ReadLine(), out price))
            {
                Console.Write("Invalid input. Enter a valid price: ");
            }


            // Create and add the vehicle based on the selected type
            Vehicle vehicle = null;

            switch (vehicleType)
            {
                case 1:
                    vehicle = new Car(make, model, year, price);
                    break;
                case 2:
                    vehicle = new Truck(make, model, year, price);
                    break;
                case 3:
                    vehicle = new SUV(make, model, year, price);
                    break;
            }

            // Add the created vehicle to the dealership service
            if (vehicle != null)
            {
                service.AddVehicle(vehicle);
            }
        }

        static void SearchVehicles(DealershipService service)
        {
            // Implement logic to search for vehicles
            Console.WriteLine("Searching for vehicles...");

            Console.Write("Enter search keyword: ");
            string criteria = Console.ReadLine();

            service.SearchVehicles(criteria);
        }

    }

    public abstract class Vehicle
    {
        // Properties
        public string Make { get; set; }
        public string Model { get; set; }
        public int Year { get; set; }
        public decimal Price { get; set; }

        // Constructor
        public Vehicle(string make, string model, int year, decimal price)
        {
            Make = make;
            Model = model;
            Year = year;
            Price = price;
        }

        // Abstract method to be implemented by derived classes
        public abstract void DisplayInfo();
    }

    // Derived classes for different types of vehicles

    // Derived class for cars
    public class Car : Vehicle
    {
        // Constructor
        public Car(string make, string model, int year, decimal price)
            : base(make, model, year, price) { }

        // Override the DisplayInfo method to provide specific information about cars
        public override void DisplayInfo()
        {
            Console.WriteLine($"[Car] {Year} {Make} {Model} - ${Price}");
        }
    }

    // Derived class for trucks
    public class Truck : Vehicle
    {
        public Truck(string make, string model, int year, decimal price)
            : base(make, model, year, price) { }

        // Override the DisplayInfo method to provide specific information about trucks
        public override void DisplayInfo()
        {
            Console.WriteLine($"[Truck] {Year} {Make} {Model} - ${Price}");
        }
    }

    // Derived class for SUVs
    public class SUV : Vehicle
    {
        public SUV(string make, string model, int year, decimal price)
            : base(make, model, year, price) { }

        // Override the DisplayInfo method to provide specific information about SUVs
        public override void DisplayInfo()
        {
            Console.WriteLine($"[SUV] {Year} {Make} {Model} - ${Price}");
        }
    }


    // Class representing the dealership service
    public class DealershipService
    {
        // Placeholder class for dealership service functionalities
        // Implement methods for adding vehicles, listing available vehicles, searching vehicles, and managing sales
        // List to store vehicles in the inventory
        private List<Vehicle> Inventory { get; set; }

        // Constructor
        public DealershipService()
        {
            Inventory = new List<Vehicle>();
        }

        // Method to add a vehicle to the inventory
        public void AddVehicle(Vehicle vehicle)
        {
            Inventory.Add(vehicle);
            Console.WriteLine("Vehicle added to inventory successfully.");
        }

        // Method to list available vehicles in the inventory
        public void ListAvailableVehicles()
        {
            // Check if inventory is empty
            if (Inventory.Count == 0)
            {
                Console.WriteLine("No vehicles available in the inventory.");
                return;
            }

            // Display information about each vehicle in the inventory
            Console.WriteLine("Available Vehicles:");
            foreach (var vehicle in Inventory)
            {
                vehicle.DisplayInfo();
            }
        }

        // Method to search for vehicles based on criteria
        public void SearchVehicles(string criteria)
        {
            if (Inventory.Count == 0)
            {
                Console.WriteLine("No vehicles available in the inventory.");
                return;
            }

            List<Vehicle> matchingVehicles = new List<Vehicle>();
            foreach (var vehicle in Inventory)
            {
                if (vehicle.Make.IndexOf(criteria, StringComparison.OrdinalIgnoreCase) >= 0 ||
                    vehicle.Model.IndexOf(criteria, StringComparison.OrdinalIgnoreCase) >= 0 ||
                    vehicle.Price.ToString().IndexOf(criteria, StringComparison.OrdinalIgnoreCase) >= 0)
                {
                    matchingVehicles.Add(vehicle);
                }
            }

            if (matchingVehicles.Count == 0)
            {
                Console.WriteLine("No vehicles found matching the search criteria.");
            }
            else
            {
                Console.WriteLine("Search Results:");
                foreach (var vehicle in matchingVehicles)
                {
                    vehicle.DisplayInfo();
                }
            }
        }

        // Method to manage sales of vehicles
        public void ManageSales()
        {
            if (Inventory.Count == 0)
            {
                Console.WriteLine("No vehicles available in the inventory to sell.");
                return;
            }

            Console.WriteLine("Available Vehicles for Sale:");
            for (int i = 0; i < Inventory.Count; i++)
            {
                Console.WriteLine($"{i + 1}. {Inventory[i].Make} {Inventory[i].Model} ({Inventory[i].Year}) - ${Inventory[i].Price}");
            }

            Console.WriteLine("Select a vehicle to sell (enter the corresponding number):");
            int selectedIndex;
            if (!int.TryParse(Console.ReadLine(), out selectedIndex) || selectedIndex < 1 || selectedIndex > Inventory.Count)
            {
                Console.WriteLine("Invalid selection. Please enter a valid number.");
                return;
            }

            Vehicle selectedVehicle = Inventory[selectedIndex - 1];

            Console.WriteLine("Selected Vehicle:");
            selectedVehicle.DisplayInfo();

            Console.WriteLine("Enter buyer information:");
            Console.Write("Name: ");
            string buyerName = Console.ReadLine();
            Console.Write("Email: ");
            string buyerEmail = Console.ReadLine();

            Console.WriteLine("Confirm sale of the selected vehicle? (Y/N)");
            string confirmation = Console.ReadLine();
            if (confirmation.ToUpper() == "Y")
            {
                Inventory.Remove(selectedVehicle);
                Console.WriteLine("Sale completed successfully. Vehicle removed from inventory.");
            }
            else
            {
                Console.WriteLine("Sale canceled. Vehicle remains in inventory.");
            }
        }
    }

}
