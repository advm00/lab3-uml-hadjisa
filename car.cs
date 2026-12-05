using System;

namespace Lab3UmlHADJISA_Adam
{
    internal class Car
    {
        // Properties
        public string Brand { get; set; }
        public string Model { get; set; }
        public int Year { get; set; }
        public double Price { get; set; }

        // Constructor
        public Car(string brand, string model, int year, double price)
        {
            Brand = brand;
            Model = model;
            Year = year;
            Price = price;
        }

        // Method 1
        public void DisplayInfo()
        {
            Console.WriteLine($"Car: {Brand} {Model} ({Year}) - ${Price}");
        }

        // Method 2
        public void ApplyDiscount(double amount)
        {
            Price = Price - amount;
            Console.WriteLine($"New price after ${amount} discount: ${Price}");
        }
    }
}