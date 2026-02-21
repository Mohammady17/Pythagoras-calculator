using System;
namespace BackEnd_Practice
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Enter side A:");
            var sideA = Convert.ToDouble(Console.ReadLine());
            Console.WriteLine("Enter side B:");
            var sideB = Convert.ToDouble(Console.ReadLine());

            var sideC = Math.Sqrt(Math.Pow(sideA, 2) + Math.Pow(sideB, 2));
            Console.WriteLine($"The result is {sideC}");
        }
    }
}
