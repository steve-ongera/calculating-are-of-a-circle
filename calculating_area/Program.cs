using System;

namespace CircleAreaCalculator
{
    class Program
    {
        static void Main(string[] args)
        {
            // Ask for the user's name
            Console.Write("Enter your name: ");
            string name = Console.ReadLine();

            // Ask for the radius
            Console.Write("Enter the radius of the circle: ");
            string input = Console.ReadLine();
            double radius = Convert.ToDouble(input);

            // Calculate area (πr²)
            double area = Math.PI * radius * radius;

            // Display result
            Console.WriteLine($"{name}, the area of the circle whose radius is {radius} = {area:F2}");

            Console.ReadLine(); // Keep console window open
        }
    }
}
