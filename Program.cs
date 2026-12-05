using System;

namespace Lab3UmlHADJISA_Adam
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string studentName = "Adam";
            int labNumber = 3;
            double gradeGoal = 92.0;
            bool isSubmitted = true;

            Console.WriteLine("--- Data Types ---");
            Console.WriteLine("Student: " + studentName);
            Console.WriteLine("Lab: " + labNumber);
            Console.WriteLine("Goal: " + gradeGoal);
            Console.WriteLine("Submitted: " + isSubmitted);

            Console.WriteLine("\n--- Methods ---");
            GreetUser(studentName);
            int sum = AddNumbers(10, 25);
            Console.WriteLine("10 + 25 = " + sum);

            Console.WriteLine("\n--- Class Overview ---");
            Car myCar = new Car("Toyota", "Corolla", 2021, 18500.00);
            myCar.DisplayInfo();
            myCar.ApplyDiscount(1500.00);

            Car secondCar = new Car("Honda", "Civic", 2023, 24000.00);
            secondCar.DisplayInfo();
        }

        static void GreetUser(string name)
        {
            Console.WriteLine("Hello " + name + ", welcome to Lab 3");
        }

        static int AddNumbers(int a, int b)
        {
            return a + b;
        }
    }
}