using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace INTEGRATIVETECH
{

    abstract class Vehicle
    {
        //encapsulating variables here,  CurrentLoad is private
        private double CurrentLoad;
        public string PlateNumber { get; set; }
        public double MaxCapacity { get; set; }

        //consturctor class
        protected Vehicle(string platenumber, double maxcapacity)
        { //since this an abstract class its protected, we abstract this its to be used as basis for iherited classes
            PlateNumber = platenumber;
            MaxCapacity = maxcapacity;
            CurrentLoad = 0;
        }

        public bool LoadPackage(double weight)
        {
            if (weight <= 0.0)
            {
                return false;
            }
            if (CurrentLoad + weight <= MaxCapacity)
            {
                CurrentLoad += weight;
                return true;
            }
            return false;
        }

        public abstract double CalculateDeliveryFee(double weight); //this is abstract to be ovverriden later 
    }

    class DeliveryTruck : Vehicle
    {
        public int NumberOfAxles { get; set; } //newproperty

        public DeliveryTruck(string platenumber, double maxcapacity, int numberofaxles)
            : base(platenumber, maxcapacity)
        {
            NumberOfAxles = numberofaxles;
        }

        public override double CalculateDeliveryFee(double weight)
        {
            return weight * 2.50;
        }
    }

    class Motorcycle : Vehicle
    {
        public bool HasInsulatedBox { get; set; }

        //constructor class
        public Motorcycle(string platenumber, double maxcapacity, bool hasinsulatedbox)
            : base(platenumber, maxcapacity)
        {
            HasInsulatedBox = hasinsulatedbox;
        }
        public override double CalculateDeliveryFee(double weight)
        {
            return 15.00;
        }
    }

    class Program
    {
        //this is the challenge to add  a List<string> to store history
        private static List<string> history = new List<string>();
        public static string getFromChoice(List<string> choices, string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                string inp = Console.ReadLine();
                if (choices.Contains(inp))
                {
                    return inp;
                }
            }
        }

        public static double getDouble(string prompt)
        {
            double result;
            while (true)
            {
                Console.Write(prompt);
                string input = Console.ReadLine();
                if (double.TryParse(input, out result) && result >= 0)
                {
                    return result;
                }
            }
        }
        public static void Main(string[] args)
        {
            while (true)
            {
                Console.WriteLine("\n==LOGISTICS MANAGEMENT SYSTEM by hannali==");

                Console.Write("Enter Customer Name: ");
                string name = Console.ReadLine();

                //i use helpers here to validate it
                string subStatus = getFromChoice(new List<string> { "Premium", "Standard" }, "Subscription Status (Premium/Standard): ");
                string vehiclePref = getFromChoice(new List<string> { "Truck", "Motorcycle" }, "Vehicle Preference (Truck/Motorcycle): ").ToLower();
                double weight = getDouble("Package Weight (kg): ");


                Vehicle selectedVehicle;
                if (vehiclePref == "truck")
                {
                    selectedVehicle = new DeliveryTruck("ISUZU", 1000.0, 4);
                }
                else
                {
                    selectedVehicle = new Motorcycle("HANABISHI", 50.0, true);
                }

                if (selectedVehicle.LoadPackage(weight))
                {
                    double fee = selectedVehicle.CalculateDeliveryFee(weight);

                    string record = $"{name} ({subStatus}) - {vehiclePref} - Fee: ${fee:F2}";
                    history.Add(record);
                    Console.WriteLine("Transaction Successful!");
                }
                else
                {
                    Console.WriteLine($"Transaction Failed! The {vehiclePref} can only hold {selectedVehicle.MaxCapacity}kg.");
                }

                Console.Write("\nAdd another transaction? (y/n): ");
                if (Console.ReadLine().ToLower() != "y") break;
            }

            Console.WriteLine("\n--- FINAL TRANSACTION REPORT ---");
            foreach (string i in history)
            {
                Console.WriteLine(i);
            }
        }
    }
}
