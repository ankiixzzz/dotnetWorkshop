using System;
using System.Collections.Generic;

namespace dotnetWorkshop
{
    //    internal class Program
    //    {
    //        static void Main(string[] args)
    //        {
    //            Task1();
    //            Task2();
    //            Task3();
    //            Task4();
    //            Task5();
    //            Task6();
    //        }

    //        //  TASK 1
    //        static void Task1()
    //        {
    //            Console.WriteLine("\n--- Task 1: String Interpolation ---");
    //            string userName = "Ankita Raut";
    //            int luckyNumber = 5;
    //            Console.WriteLine($"Hello, {userName}! Your lucky number is {luckyNumber}.");
    //        }

    //        //  TASK 2
    //        static void Task2()
    //        {
    //            Console.WriteLine("\n--- Task 2: Constants ---");
    //            double radius = 5;
    //            Console.WriteLine($"Area of circle: {Circle.CalculateArea(radius)}");
    //            Console.WriteLine($"Perimeter of circle: {Circle.CalculatePerimeter(radius)}");
    //        }

    //        //  TASK 3
    //        static void Task3()
    //        {
    //            Console.WriteLine("\n--- Task 3: Data Types and Type Conversion ---");

    //            byte b = 10;
    //            short s = 200;
    //            int i = 1000;
    //            long l = 100000L;
    //            float f = 3.14f;
    //            double d = 9.81;
    //            decimal dec = 12.34m;
    //            char c = 'A';
    //            bool flag = true;

    //            string intToString = 42.ToString();
    //            double stringToDouble = Convert.ToDouble("3.14");

    //            Console.WriteLine($"byte: {b}");
    //            Console.WriteLine($"short: {s}");
    //            Console.WriteLine($"int: {i}");
    //            Console.WriteLine($"long: {l}");
    //            Console.WriteLine($"float: {f}");
    //            Console.WriteLine($"double: {d}");
    //            Console.WriteLine($"decimal: {dec}");
    //            Console.WriteLine($"char: {c}");
    //            Console.WriteLine($"bool: {flag}");
    //            Console.WriteLine($"int to string: {intToString}");
    //            Console.WriteLine($"string to double: {stringToDouble}");
    //        }

    //        //  TASK 4
    //        static void Task4()
    //        {
    //            Console.WriteLine("\n--- Task 4: Arrays ---");
    //            int[] favoriteNumbers = { 7, 21, 3, 14, 9 };

    //            Array.Sort(favoriteNumbers);
    //            Array.Reverse(favoriteNumbers);

    //            Console.WriteLine("Numbers in descending order:");
    //            foreach (int num in favoriteNumbers)
    //                Console.WriteLine(num);

    //            int position = Array.IndexOf(favoriteNumbers, 14);
    //            Console.WriteLine(position != -1
    //                ? $"The number 14 is at position {position} in the array."
    //                : "The number 14 is not in the array.");
    //        }

    //        //  TASK 5
    //        static void Task5()
    //        {
    //            Console.WriteLine("\n--- Task 5: DateTime and TimeSpan ---");
    //            DateTime birthDate = new DateTime(2004, 9, 9); // ✅ Updated DOB
    //            DateTime now = DateTime.Now;
    //            TimeSpan ageSpan = now - birthDate;
    //            int age = (int)(ageSpan.TotalDays / 365.25);

    //            Console.WriteLine($"Birthdate: {birthDate.ToShortDateString()}");
    //            Console.WriteLine($"Current date: {now}");
    //            Console.WriteLine($"Age: {age} years");

    //            DateTime newDate = birthDate.AddDays(10);
    //            Console.WriteLine($"Birthdate + 10 days: {newDate.ToShortDateString()}");
    //        }

    //        // TASK 6
    //        static void Task6()
    //        {
    //            Console.WriteLine("\n--- Task 6: Generic Collections (List & Dictionary) ---");

    //            List<string> fruits = new List<string> { "Mango", "Banana", "Apple" };
    //            fruits.Add("Orange");
    //            fruits.Remove("Banana");

    //            Console.WriteLine("Fruits list:");
    //            foreach (var fruit in fruits)
    //                Console.WriteLine(fruit);

    //            Dictionary<int, string> fruitDict = new Dictionary<int, string>
    //            {
    //                { 1, "Mango" },
    //                { 2, "Apple" },
    //                { 3, "Orange" }
    //            };
    //            fruitDict.Add(4, "Pineapple");

    //            Console.WriteLine("\nFruit Dictionary:");
    //            foreach (var kvp in fruitDict)
    //                Console.WriteLine($"ID: {kvp.Key}, Name: {kvp.Value}");
    //        }
    //    }

    //    //  Circle Class
    //    class Circle
    //    {
    //        public const double PI = 3.14;
    //        public static double CalculateArea(double radius) => PI * radius * radius;
    //        public static double CalculatePerimeter(double radius) => 2 * PI * radius;
    //    }
}
