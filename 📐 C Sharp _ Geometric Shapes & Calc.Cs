using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
class Program
{
    static List<string> history = new List<string>();
    static void Main()
    {
        while (true)
        {
            Console.Clear();
            Console.ForegroundColor = ConsoleColor.Magenta;
            Console.WriteLine("=== Welcome To -->ELOSTORA<-- Program ===");
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("\n=== Home Page ===");
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine("\n1.Geometric Shapes");
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("\n2.Calculator");
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("\n3.History");
            Console.ForegroundColor = ConsoleColor.DarkRed;
            Console.WriteLine("\n4.Exit");
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("\n****************************");
            Console.ResetColor();
            Console.Write("\nEnter the item number : ");
            string choice = Console.ReadLine();
            switch (choice)
            {
                case "1":
                    GeometricProgram();
                    break;
                case "2":
                    Calculator();
                    break;
                case "3":
                    History();
                    break;
                case "4":
                    Environment.Exit(0);
                    break;
                default:
                    Console.ForegroundColor = ConsoleColor.DarkRed;
                    Console.WriteLine("Invalid Choice..Please Try Again.");
                    Console.ResetColor();
                    Console.ReadKey();
                    break;
            }
        }
    }

    static void GeometricProgram()
    {
        bool isOpen = true;
        while (isOpen)
        {
            Console.Clear();
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("=== Select The Shape ===");
            Console.ResetColor();
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine("1.-->Square");
            Console.WriteLine("2.-->Triangle");
            Console.WriteLine("3.-->Circle");
            Console.WriteLine("4.-->Rhombus");
            Console.WriteLine("5.-->Hexagon");
            Console.WriteLine("6.-->Cube");
            Console.WriteLine("7.-->Cylinder");
            Console.WriteLine("8.-->Cone");
            Console.WriteLine("9.-->Pyramid");
            Console.ForegroundColor = ConsoleColor.DarkRed;
            Console.WriteLine("****************************");
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("\n10.Back To Home Page");
            Console.WriteLine("11.View History");
            Console.ForegroundColor = ConsoleColor.DarkRed;
            Console.WriteLine("12.Exit");
            Console.ResetColor();
            Console.Write("Enter The Item Number : ");
            string shapechoice = Console.ReadLine();
            if (shapechoice == "10") return;
            if (shapechoice == "11")
            {
                History();
                continue;
            }
            if (shapechoice == "12")
            { Environment.Exit(0); }
            switch (shapechoice)
            {
                case "1":
                    Square(ref isOpen);
                    break;
                case "2":
                    Triangle(ref isOpen);
                    break;
                case "3":
                    Circle(ref isOpen);
                    break;
                case "4":
                    Rhombus(ref isOpen);
                    break;
                case "5":
                    Hexagon(ref isOpen);
                    break;
                case "6":
                    Cube(ref isOpen);
                    break;
                case "7":
                    Cylinder(ref isOpen);
                    break;
                case "8":
                    Cone(ref isOpen);
                    break;
                case "9":
                    Pyramid(ref isOpen);
                    break;
                default:
                    Console.ForegroundColor = ConsoleColor.DarkRed;
                    Console.WriteLine("Invalid Choice..Please Try Again*_*");
                    Console.ResetColor();
                    Console.ReadKey();
                    break;
            }
        }
    }

    static void Square(ref bool isOpen)
    {
        while (true)
        {
            Console.Clear();
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("=== Square ===");
            Console.ResetColor();
            Console.ForegroundColor = ConsoleColor.DarkYellow;
            Console.WriteLine("1.Area");
            Console.WriteLine("2.Perimeter");
            Console.ForegroundColor = ConsoleColor.DarkBlue;
            Console.WriteLine("****************************");
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("\n3.Back To Shapes");
            Console.WriteLine("4.View History");
            Console.WriteLine("5.Back To Home Page");
            Console.ForegroundColor = ConsoleColor.DarkRed;
            Console.WriteLine("6.Exit");
            Console.ResetColor();
            Console.Write("Enter The Item Number : ");
            string Operation = Console.ReadLine();
            if (Operation == "3") break;
            if (Operation == "4")
            {
                History();
                continue;
            }
            if (Operation == "5")
            {
                isOpen = false;
                return;
            };
            if (Operation == "6")
            { Environment.Exit(0); }
            Console.Write("Enter The Length Of The Side : ");
            double side = GetValidDouble();
            switch (Operation)
            {
                case "1":
                    double area = side * side;
                    Console.ForegroundColor = ConsoleColor.Yellow;
                    Console.WriteLine($"Area = {area}");
                    Console.ResetColor();
                    history.Add($"Square -> Area: {area}");
                    break;
                case "2":
                    double perimeter = 4 * side;
                    Console.ForegroundColor = ConsoleColor.Yellow;
                    Console.WriteLine($"Perimeter = {perimeter}");
                    Console.ResetColor();
                    history.Add($"Square -> Perimeter: {perimeter}");
                    break;
                default:
                    Console.ForegroundColor = ConsoleColor.DarkRed;
                    Console.WriteLine("Invalid Choice..Please Try Again *_*");
                    Console.ResetColor();
                    break;
            }
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("\n1.Calculate again");
            Console.WriteLine("2.Back to Shapes");
            Console.WriteLine("3.View History");
            Console.WriteLine("4.Back to Home Page");
            Console.ForegroundColor = ConsoleColor.DarkRed;
            Console.WriteLine("5.Exit");
            Console.ResetColor();
            Console.Write("Enter the item number : ");
            string nextStep = Console.ReadLine();
            if (nextStep == "2") break;
            if (nextStep == "3")
            {
                History();
                continue;
            }
            if (nextStep == "4")
            {
                isOpen = false;
                return;
            }
            if (nextStep == "5")
            { Environment.Exit(0); }
        }
    }

    static void Triangle(ref bool isOpen)
    {
        while (true)
        {
            Console.Clear();
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("=== Triangle ===");
            Console.ResetColor();
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("1.Area");
            Console.WriteLine("2.Perimeter");
            Console.ForegroundColor = ConsoleColor.DarkBlue;
            Console.WriteLine("****************************");
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("\n3.Back To Shapes");
            Console.WriteLine("4.View History");
            Console.WriteLine("5.Back To Home Page");
            Console.ForegroundColor = ConsoleColor.DarkRed;
            Console.WriteLine("6.Exit");
            Console.ResetColor();
            Console.Write("Enter The Item Number : ");
            string Operation = Console.ReadLine();
            if (Operation == "3") break;
            if (Operation == "4")
            {
                History();
                continue;
            }
            if (Operation == "5")
            {
                isOpen = false;
                return;
            };
            if (Operation == "6")
            { Environment.Exit(0); }
            Console.Write("Enter The Base Length : ");
            double baselength = GetValidDouble();
            Console.Write("Enter The Height : ");
            double height = GetValidDouble();
            switch (Operation)
            {
                case "1":
                    double area = 0.5 * baselength * height;
                    Console.ForegroundColor = ConsoleColor.Yellow;
                    Console.WriteLine($"Area = {area}");
                    Console.ResetColor();
                    history.Add($"Triangle -> Area: {area}");
                    break;
                case "2":
                    Console.Write("Enter the length of side 2 : ");
                    double side2 = GetValidDouble();
                    Console.Write("Enter the length of side 3 : ");
                    double side3 = GetValidDouble();
                    double perimeter = baselength + side2 + side3;
                    Console.ForegroundColor = ConsoleColor.Green;
                    Console.WriteLine($"Perimeter = {perimeter}");
                    Console.ResetColor();
                    history.Add($"Triangle - Perimeter: {perimeter}");
                    break;
                default:
                    Console.ForegroundColor = ConsoleColor.DarkRed;
                    Console.WriteLine("Invalid choice. Please try again *_*");
                    Console.ResetColor();
                    break;
            }
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("\n1.Calculate again");
            Console.WriteLine("2.Back to Shapes");
            Console.WriteLine("3.View History");
            Console.WriteLine("4.Back to Home Page");
            Console.ForegroundColor = ConsoleColor.DarkRed;
            Console.WriteLine("5.Exit");
            Console.ResetColor();
            Console.Write("Enter the item number : ");
            string nextStep = Console.ReadLine();
            if (nextStep == "2") break;
            if (nextStep == "3")
            {
                History();
                continue;
            }
            if (nextStep == "4")
            {
                isOpen = false;
                return;
            }
            if (nextStep == "5")
            { Environment.Exit(0); }
        }
    }

    static void Circle(ref bool isOpen)
    {
        while (true)
        {
            Console.Clear();
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("=== Circle ===");
            Console.ResetColor();
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("1.Area");
            Console.WriteLine("2.Circumference");
            Console.ForegroundColor = ConsoleColor.DarkBlue;
            Console.WriteLine("****************************");
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("\n3.Back to Shapes");
            Console.WriteLine("4.View History");
            Console.WriteLine("5.Back to Home Page");
            Console.ForegroundColor = ConsoleColor.DarkRed;
            Console.WriteLine("6.Exit");
            Console.ResetColor();
            Console.Write("Enter The Item Number : ");
            string operation = Console.ReadLine();
            if (operation == "3") break;
            if (operation == "4")
            {
                History();
                continue;
            }
            if (operation == "5")
            {
                isOpen = false;
                return;
            }
            if (operation == "6")
            { Environment.Exit(0); }
            Console.Write("Enter The Radius : ");
            double radius = GetValidDouble();
            switch (operation)
            {
                case "1":
                    double area = Math.PI * radius * radius;
                    Console.ForegroundColor = ConsoleColor.Yellow;
                    Console.WriteLine($"Area = {area}");
                    Console.ResetColor();
                    history.Add($"Circle - Area: {area}");
                    break;
                case "2":
                    double circumference = 2 * Math.PI * radius;
                    Console.ForegroundColor = ConsoleColor.Green;
                    Console.WriteLine($"Circumference = {circumference}");
                    Console.ResetColor();
                    history.Add($"Circle - Circumference: {circumference}");
                    break;
                default:
                    Console.ForegroundColor = ConsoleColor.DarkRed;
                    Console.WriteLine("Invalid Choice. Please Try Again*_*");
                    Console.ResetColor();
                    break;
            }
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("\n1.Calculate again");
            Console.WriteLine("2.Back to Shapes");
            Console.WriteLine("3.View History");
            Console.WriteLine("4.Back to Home Page");
            Console.ForegroundColor = ConsoleColor.DarkRed;
            Console.WriteLine("5.Exit");
            Console.ResetColor();
            Console.Write("Enter the item number : ");
            string nextStep = Console.ReadLine();
            if (nextStep == "2") break;
            if (nextStep == "3")
            {
                History();
                continue;
            }
            if (nextStep == "4")
            {
                isOpen = false;
                return;
            }
            if (nextStep == "5")
            { Environment.Exit(0); }
        }
    }

    static void Rhombus(ref bool isOpen)
    {
        while (true)
        {
            Console.Clear();
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("=== Rhombus ===");
            Console.ResetColor();
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("1.Area");
            Console.WriteLine("2.Perimeter");
            Console.ForegroundColor = ConsoleColor.DarkBlue;
            Console.WriteLine("****************************");
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("\n3.Back to Shapes");
            Console.WriteLine("4.View History");
            Console.WriteLine("5.Back to Home Page");
            Console.ForegroundColor = ConsoleColor.DarkRed;
            Console.WriteLine("6.Exit");
            Console.ResetColor();
            Console.Write("Enter the item number : ");
            string operation = Console.ReadLine();
            if (operation == "3") break;
            if (operation == "4")
            {
                History();
                continue;
            }
            if (operation == "5")
            {
                isOpen = false;
                return;
            }
            if (operation == "6")
            { Environment.Exit(0); }
            Console.Write("Enter the length of the side : ");
            double side = GetValidDouble();
            switch (operation)
            {
                case "1":
                    Console.Write("Enter the height : ");
                    double height = GetValidDouble();
                    double area = side * height;
                    Console.ForegroundColor = ConsoleColor.Green;
                    Console.WriteLine($"Area = {area}");
                    Console.ResetColor();
                    history.Add($"Rhombus - Area: {area}");
                    break;
                case "2":
                    double perimeter = 4 * side;
                    Console.ForegroundColor = ConsoleColor.Green;
                    Console.WriteLine($"Perimeter = {perimeter}");
                    Console.ResetColor();
                    history.Add($"Rhombus - Perimeter: {perimeter}");
                    break;
                default:
                    Console.ForegroundColor = ConsoleColor.DarkRed;
                    Console.WriteLine("Invalid choice..Please try again *_*");
                    Console.ResetColor();
                    break;
            }
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("\n1.Calculate again");
            Console.WriteLine("2.Back to Shapes");
            Console.WriteLine("3.View History");
            Console.WriteLine("4.Back to Home Page");
            Console.ForegroundColor = ConsoleColor.DarkRed;
            Console.WriteLine("5.Exit");
            Console.ResetColor();
            Console.Write("Enter the item number : ");
            string nextStep = Console.ReadLine();
            if (nextStep == "2") break;
            if (nextStep == "3")
            {
                History();
                continue;
            }
            if (nextStep == "4")
            {
                isOpen = false;
                return;
            }
            if (nextStep == "5")
            { Environment.Exit(0); }
        }
    }

    static void Hexagon(ref bool isOpen)
    {
        while (true)
        {
            Console.Clear();
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("=== Hexagon ===");
            Console.ResetColor();
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("1.Area");
            Console.WriteLine("2.Perimeter");
            Console.ForegroundColor = ConsoleColor.DarkBlue;
            Console.WriteLine("****************************");
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("\n3.Back to Shapes");
            Console.WriteLine("4.View History");
            Console.WriteLine("5.Back to Home Page");
            Console.ForegroundColor = ConsoleColor.DarkRed;
            Console.WriteLine("6.Exit");
            Console.ResetColor();
            Console.Write("Enter the item number : ");
            string operation = Console.ReadLine();
            if (operation == "3") break;
            if (operation == "4")
            {
                History();
                continue;
            }
            if (operation == "5")
            {
                isOpen = false;
                return;
            }
            if (operation == "6")
            { Environment.Exit(0); }
            Console.Write("Enter the length of the side : ");
            double side = GetValidDouble();
            switch (operation)
            {
                case "1":
                    double area = (3 * Math.Sqrt(3) * Math.Pow(side, 2)) / 2;
                    Console.ForegroundColor = ConsoleColor.Green;
                    Console.WriteLine($"Area = {area}");
                    Console.ResetColor();
                    history.Add($"Hexagon - Area: {area}");
                    break;
                case "2":
                    double perimeter = 6 * side;
                    Console.ForegroundColor = ConsoleColor.Green;
                    Console.WriteLine($"Perimeter = {perimeter}");
                    Console.ResetColor();
                    history.Add($"Hexagon - Perimeter: {perimeter}");
                    break;
                default:
                    Console.ForegroundColor = ConsoleColor.DarkRed;
                    Console.WriteLine("Invalid choice..Please try again *_*");
                    Console.ResetColor();
                    break;
            }
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("\n1.Calculate again");
            Console.WriteLine("2.Back to Shapes");
            Console.WriteLine("3.View History");
            Console.WriteLine("4.Back to Home Page");
            Console.ForegroundColor = ConsoleColor.DarkRed;
            Console.WriteLine("5.Exit");
            Console.ResetColor();
            Console.Write("Enter the item number : ");
            string nextStep = Console.ReadLine();
            if (nextStep == "2") break;
            if (nextStep == "3")
            {
                History();
                continue;
            }
            if (nextStep == "4")
            {
                isOpen = false;
                return;
            }
            if (nextStep == "5")
            { Environment.Exit(0); }
        }
    }

    static void Cube(ref bool isOpen)
    {
        while (true)
        {
            Console.Clear();
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("=== Cube ===");
            Console.ResetColor();
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("1.Volume");
            Console.WriteLine("2.Surface Area");
            Console.ForegroundColor = ConsoleColor.DarkBlue;
            Console.WriteLine("****************************");
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("\n3.Back to Shapes");
            Console.WriteLine("4.View History");
            Console.WriteLine("5.Back to Home Page");
            Console.ForegroundColor = ConsoleColor.DarkRed;
            Console.WriteLine("6.Exit");
            Console.ResetColor();
            Console.Write("Enter the item number : ");
            string operation = Console.ReadLine();
            if (operation == "3") break;
            if (operation == "4")
            {
                History();
                continue;
            }
            if (operation == "5")
            {
                isOpen = false;
                return;
            }
            if (operation == "6")
            { Environment.Exit(0); }
            Console.Write("Enter the length of the side : ");
            double side = GetValidDouble();
            switch (operation)
            {
                case "1":
                    double volume = Math.Pow(side, 3);
                    Console.ForegroundColor = ConsoleColor.Green;
                    Console.WriteLine($"Volume = {volume}");
                    Console.ResetColor();
                    history.Add($"Cube - Volume: {volume}");
                    break;
                case "2":
                    double surfaceArea = 6 * Math.Pow(side, 2);
                    Console.ForegroundColor = ConsoleColor.Green;
                    Console.WriteLine($"Surface Area = {surfaceArea}");
                    Console.ResetColor();
                    history.Add($"Cube - Surface Area: {surfaceArea}");
                    break;
                default:
                    Console.ForegroundColor = ConsoleColor.DarkRed;
                    Console.WriteLine("Invalid choice..Please try again *_*");
                    Console.ResetColor();
                    break;
            }
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("\n1.Calculate again");
            Console.WriteLine("2.Back to Shapes");
            Console.WriteLine("3.View History");
            Console.WriteLine("4.Back to Home Page");
            Console.ForegroundColor = ConsoleColor.DarkRed;
            Console.WriteLine("5.Exit");
            Console.ResetColor();
            Console.Write("Enter the item number : ");
            string nextStep = Console.ReadLine();
            if (nextStep == "2") break;
            if (nextStep == "3")
            {
                History();
                continue;
            }
            if (nextStep == "4")
            {
                isOpen = false;
                return;
            }
            if (nextStep == "5")
            { Environment.Exit(0); }
        }
    }

    static void Cylinder(ref bool isOpen)
    {
        while (true)
        {
            Console.Clear();
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("=== Cylinder ===");
            Console.ResetColor();
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("1.Volume");
            Console.WriteLine("2.Surface Area");
            Console.ForegroundColor = ConsoleColor.DarkBlue;
            Console.WriteLine("****************************");
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("\n3.Back to Shapes");
            Console.WriteLine("4.View History");
            Console.WriteLine("5.Back to Home Page");
            Console.ForegroundColor = ConsoleColor.DarkRed;
            Console.WriteLine("6.Exit");
            Console.ResetColor();
            Console.Write("Enter the item number : ");
            string operation = Console.ReadLine();
            if (operation == "3") break;
            if (operation == "4")
            {
                History();
                continue;
            }
            if (operation == "5")
            {
                isOpen = false;
                return;
            }
            if (operation == "6")
            { Environment.Exit(0); }
            Console.Write("Enter the radius : ");
            double radius = GetValidDouble();
            Console.Write("Enter the height : ");
            double height = GetValidDouble();
            switch (operation)
            {
                case "1":
                    double volume = Math.PI * Math.Pow(radius, 2) * height;
                    Console.ForegroundColor = ConsoleColor.Green;
                    Console.WriteLine($"Volume = {volume}");
                    Console.ResetColor();
                    history.Add($"Cylinder - Volume: {volume}");
                    break;
                case "2":
                    double surfaceArea = 2 * Math.PI * radius * (radius + height);
                    Console.ForegroundColor = ConsoleColor.Green;
                    Console.WriteLine($"Surface Area = {surfaceArea}");
                    Console.ResetColor();
                    history.Add($"Cylinder - Surface Area: {surfaceArea}");
                    break;
                default:
                    Console.ForegroundColor = ConsoleColor.DarkRed;
                    Console.WriteLine("Invalid choice..Please try again *_*");
                    Console.ResetColor();
                    break;
            }
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("\n1.Calculate again");
            Console.WriteLine("2.Back to Shapes");
            Console.WriteLine("3.View History");
            Console.WriteLine("4.Back to Home Page");
            Console.ForegroundColor = ConsoleColor.DarkRed;
            Console.WriteLine("5.Exit");
            Console.ResetColor();
            Console.Write("Enter the item number : ");
            string nextStep = Console.ReadLine();
            if (nextStep == "2") break;
            if (nextStep == "3")
            {
                History();
                continue;
            }
            if (nextStep == "4")
            {
                isOpen = false;
                return;
            }
            if (nextStep == "5")
            { Environment.Exit(0); }
        }
    }

    static void Cone(ref bool isOpen)
    {
        while (true)
        {
            Console.Clear();
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("=== Cone ===");
            Console.ResetColor();
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("1.Volume");
            Console.WriteLine("2.Surface Area");
            Console.ForegroundColor = ConsoleColor.DarkBlue;
            Console.WriteLine("****************************");
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("\n3.Back to Shapes");
            Console.WriteLine("4.View History");
            Console.WriteLine("5.Back to Home Page");
            Console.ForegroundColor = ConsoleColor.DarkRed;
            Console.WriteLine("6.Exit");
            Console.ResetColor();
            Console.Write("Enter the item number : ");
            string operation = Console.ReadLine();
            if (operation == "3") break;
            if (operation == "4")
            {
                History();
                continue;
            }
            if (operation == "5")
            {
                isOpen = false;
                return;
            }
            if (operation == "6")
            { Environment.Exit(0); }
            Console.Write("Enter the radius : ");
            double radius = GetValidDouble();
            Console.Write("Enter the height : ");
            double height = GetValidDouble();
            switch (operation)
            {
                case "1":
                    double volume = (1.0 / 3) * Math.PI * Math.Pow(radius, 2) * height;
                    Console.ForegroundColor = ConsoleColor.Green;
                    Console.WriteLine($"Volume = {volume}");
                    Console.ResetColor();
                    history.Add($"Cone - Volume: {volume}");
                    break;
                case "2":
                    double slantHeight = Math.Sqrt(Math.Pow(radius, 2) + Math.Pow(height, 2));
                    double surfaceArea = Math.PI * radius * (radius + slantHeight);
                    Console.ForegroundColor = ConsoleColor.Green;
                    Console.WriteLine($"Surface Area = {surfaceArea}");
                    Console.ResetColor();
                    history.Add($"Cone - Surface Area: {surfaceArea}");
                    break;
                default:
                    Console.ForegroundColor = ConsoleColor.DarkRed;
                    Console.WriteLine("Invalid choice..Please try again *_*");
                    Console.ResetColor();
                    break;
            }
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("\n1.Calculate again");
            Console.WriteLine("2.Back to Shapes");
            Console.WriteLine("3.View History");
            Console.WriteLine("4.Back to Home Page");
            Console.ForegroundColor = ConsoleColor.DarkRed;
            Console.WriteLine("5.Exit");
            Console.ResetColor();
            Console.Write("Enter the item number : ");
            string nextStep = Console.ReadLine();
            if (nextStep == "2") break;
            if (nextStep == "3")
            {
                History();
                continue;
            }
            if (nextStep == "4")
            {
                isOpen = false;
                return;
            }
            if (nextStep == "5") Environment.Exit(0);
        }
    }

    static void Pyramid(ref bool isOpen)
    {
        while (true)
        {
            Console.Clear();
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("=== Pyramid ===");
            Console.ResetColor();
            Console.WriteLine("1.Volume");
            Console.WriteLine("2.Surface Area");
            Console.ForegroundColor = ConsoleColor.DarkBlue;
            Console.WriteLine("****************************");
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("\n3.Back to Shapes");
            Console.WriteLine("4.View History");
            Console.WriteLine("5.Back to Home Page");
            Console.ForegroundColor = ConsoleColor.DarkRed;
            Console.WriteLine("6.Exit");
            Console.ResetColor();
            Console.Write("Enter the item number : ");
            string operation = Console.ReadLine();
            if (operation == "3") break;
            if (operation == "4")
            {
                History();
                continue;
            }
            if (operation == "5")
            {
                isOpen = false;
                return;
            }
            if (operation == "6")
            { Environment.Exit(0); }
            Console.Write("Enter the base length : ");
            double baseLength = GetValidDouble();
            Console.Write("Enter the height : ");
            double height = GetValidDouble();
            switch (operation)
            {
                case "1":
                    double volume = (1.0 / 3) * Math.Pow(baseLength, 2) * height;
                    Console.ForegroundColor = ConsoleColor.Green;
                    Console.WriteLine($"Volume = {volume}");
                    Console.ResetColor();
                    history.Add($"Pyramid - Volume: {volume}");
                    break;
                case "2":
                    double slantHeight = Math.Sqrt(Math.Pow(baseLength / 2, 2) + Math.Pow(height, 2));
                    double surfaceArea = Math.Pow(baseLength, 2) + 2 * baseLength * slantHeight;
                    Console.ForegroundColor = ConsoleColor.Green;
                    Console.WriteLine($"Surface Area = {surfaceArea}");
                    Console.ResetColor();
                    history.Add($"Pyramid - Surface Area: {surfaceArea}");
                    break;
                default:
                    Console.ForegroundColor = ConsoleColor.DarkRed;
                    Console.WriteLine("Invalid choice..Please try again *_*");
                    Console.ResetColor();
                    break;
            }
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("\n1.Calculate again");
            Console.WriteLine("2.Back to Shapes");
            Console.WriteLine("3.View History");
            Console.WriteLine("4.Back to Home Page");
            Console.ForegroundColor = ConsoleColor.DarkRed;
            Console.WriteLine("5.Exit");
            Console.ResetColor();
            Console.Write("Enter the item number : ");
            string nextStep = Console.ReadLine();
            if (nextStep == "2") break;
            if (nextStep == "3")
            {
                History();
                continue;
            }
            if (nextStep == "4")
            {
                isOpen = false;
                return;
            }
            if (nextStep == "5")
            { Environment.Exit(0); }
        }
    }

    static void Calculator()
    {
        while (true)
        {
            Console.Clear();
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("=== Calculator ===");
            Console.ForegroundColor = ConsoleColor.Blue;
            Console.WriteLine("1.-->Addition (+)");
            Console.WriteLine("2.-->Subtraction (-)");
            Console.WriteLine("3.-->Multiplication (*)");
            Console.WriteLine("4.-->Division (/)");
            Console.WriteLine("5.-->Square (x²)");
            Console.WriteLine("6.-->Square Root (√x)");
            Console.WriteLine("7.-->Others Operations");
            Console.WriteLine("=======================");
            Console.WriteLine("8.Advanced Calculator");
            Console.WriteLine("=======================");
            Console.ForegroundColor = ConsoleColor.DarkBlue;
            Console.WriteLine("\n****************************");
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("\n9.Back To Home Page");
            Console.WriteLine("10.View History");
            Console.ForegroundColor = ConsoleColor.DarkRed;
            Console.WriteLine("11.Exit");
            Console.ResetColor();
            Console.Write("Enter the item number : ");
            string operation = Console.ReadLine();
            if (operation == "9") return;
            if (operation == "10")
            {
                History();
                continue;
            }
            if (operation == "11")
            { Environment.Exit(0); }
            double result = 0;
            switch (operation)
            {
                case "1":
                    Console.Write("Enter The Number Of Values To Add : ");
                    int countadd = GetValidInt();
                    double[] numbersAdd = GetNumbers(countadd);
                    result = numbersAdd.Sum();
                    Console.ForegroundColor = ConsoleColor.Green;
                    Console.WriteLine($"Result: {string.Join(" + ", numbersAdd)} = {result}");
                    Console.ResetColor();
                    history.Add($"Calculator -> Addition: {string.Join(" + ", numbersAdd)}");
                    break;
                case "2":
                    Console.Write("Enter The Number Of Values To Subtract: ");
                    int countsub = GetValidInt();
                    double[] numbersSub = GetNumbers(countsub);
                    result = numbersSub[0];
                    for (int i = 1; i < numbersSub.Length; i++) { result -= numbersSub[i]; }
                    Console.ForegroundColor = ConsoleColor.Green;
                    Console.WriteLine($"Result: {string.Join(" - ", numbersSub)} = {result}");
                    Console.ResetColor();
                    history.Add($"Calculator -> Subtraction: {string.Join(" - ", numbersSub)} = {result}");
                    break;
                case "3":
                    Console.Write("Enter The Number Of Values To Multiply: ");
                    int countMul = GetValidInt();
                    double[] numbersMul = GetNumbers(countMul);
                    result = 1;
                    foreach (var num in numbersMul) { result *= num; }
                    Console.ForegroundColor = ConsoleColor.Green;
                    Console.WriteLine($"Result: {string.Join(" * ", numbersMul)} = {result}");
                    Console.ResetColor();
                    history.Add($"Calculator -> Multiplication: {string.Join(" * ", numbersMul)} = {result}");
                    break;
                case "4":
                    Console.Write("Enter The Number Of Values To Divide: ");
                    int countDiv = GetValidInt();
                    double[] numbersDiv = GetNumbers(countDiv);
                    result = numbersDiv[0];
                    for (int i = 1; i < numbersDiv.Length; i++)
                    {
                        if (numbersDiv[i] == 0)
                        {
                            Console.ForegroundColor = ConsoleColor.DarkRed;
                            Console.WriteLine("Cannot divide by zero *_*");
                            Console.ResetColor();
                            continue;
                        }
                        result /= numbersDiv[i];
                    }
                    Console.ForegroundColor = ConsoleColor.Green;
                    Console.WriteLine($"Result: {string.Join(" / ", numbersDiv)} = {result}");
                    Console.ResetColor();
                    history.Add($"Calculator - Division: {string.Join(" / ", numbersDiv)} = {result}");
                    break;
                case "5":
                    Console.Write("Enter the number : ");
                    double numSquare = GetValidDouble();
                    result = Math.Pow(numSquare, 2);
                    Console.ForegroundColor = ConsoleColor.Green;
                    Console.WriteLine($"Result: {numSquare}² = {result}");
                    Console.ResetColor();
                    history.Add($"Calculator - Square: {numSquare}² = {result}");
                    break;

                case "6":
                    Console.Write("Enter the number : ");
                    double numSqrt = GetValidDouble();
                    if (numSqrt < 0)
                    {
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine("Cannot Calculate Square Root Of A Negative Number*_*");
                        Console.ResetColor();
                        continue;
                    }
                    result = Math.Sqrt(numSqrt);
                    Console.ForegroundColor = ConsoleColor.Green;
                    Console.WriteLine($"Result: √{numSqrt} = {result}");
                    Console.ResetColor();
                    history.Add($"Calculator - Square Root: √{numSqrt} = {result}");
                    break;
                case "7":
                    PerformAdvancedOperations();
                    break;
                case "8":
                    InteractiveCalculatorMode();
                    break;

                default:
                    Console.ForegroundColor = ConsoleColor.DarkRed;
                    Console.WriteLine("Invalid Choice..Please Try Again *_*");
                    Console.ResetColor();
                    break;
            }
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("\n1.return");
            Console.WriteLine("2.Back to Home Page");
            Console.WriteLine("3.View History");
            Console.ForegroundColor = ConsoleColor.DarkRed;
            Console.WriteLine("4.Exit");
            Console.ResetColor();
            Console.Write("Enter the item number : ");
            string nextStep = Console.ReadLine();
            if (nextStep == "2") return;
            if (nextStep == "3")
            {
                History();
                continue;
            }
            if (nextStep == "4")
            { Environment.Exit(0); }
        }
    }

    static void InteractiveCalculatorMode()
    {
        while (true)
        {
            Console.Clear();
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("=== Welcome To Advanced Calculator ===");
            Console.ResetColor();
            Console.ForegroundColor = ConsoleColor.DarkBlue;
            Console.WriteLine("\nEnter (m) to display the menu...");
            Console.WriteLine("\nEnter The Numbers Of Calculations As You Want : ");
            Console.ResetColor();
            Console.Write("\n--->");
            string input = Console.ReadLine().Trim().ToLower();
            if (input == "m") return;
            try
            {
                double result = EvaluateExpression(input);
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine($"\nThe Result : {result}");
                Console.ResetColor();
                history.Add($"Interactive Mode: {input} = {result}");
            }
            catch (Exception ex)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($"Error : {ex.Message}");
                Console.ResetColor();
            }
            Console.WriteLine("\nPress any key to continue...");
            Console.ReadKey();
        }
    }

    static double EvaluateExpression(string expression)
    {
        List<string> tokens = Tokenize(expression);
        List<string> postfix = InfixToPostfix(tokens);
        return EvaluatePostfix(postfix);
    }
    static List<string> Tokenize(string expression)
    {
        List<string> tokens = new List<string>();
        int pos = 0;
        while (pos < expression.Length)
        {
            switch (expression[pos])
            {
                case ' ':
                    pos++;
                    break;
                case var digit when (digit >= '0' && digit <= '9') || digit == '.':
                    tokens.Add(ReadNumber(expression, ref pos));
                    break;
                case var letter when (letter >= 'a' && letter <= 'z'):
                    tokens.Add(ReadFunction(expression, ref pos));
                    break;
                case '(':
                case ')':
                    tokens.Add(expression[pos++].ToString());
                    break;
                case '+':
                case '-':
                case '*':
                case '/':
                case '^':
                    tokens.Add(expression[pos++].ToString());
                    break;
                default:
                    throw new ArgumentException($"Invalid character: {expression[pos]}");
            }
        }
        return tokens;
    }

    static string ReadNumber(string expr, ref int pos)
    {
        string num = "";
        while (pos < expr.Length && (char.IsDigit(expr[pos]) || expr[pos] == '.'))
        {
            num += expr[pos++];
        }
        return num;
    }

    static string ReadFunction(string expr, ref int pos)
    {
        string func = "";
        while (pos < expr.Length && char.IsLetter(expr[pos]))
        {
            func += expr[pos++];
        }
        return func.ToLower();
    }

    static List<string> InfixToPostfix(List<string> tokens)
    {
        List<string> output = new List<string>();
        Stack<string> stack = new Stack<string>();

        var precedence = new Dictionary<string, int>
        {
            { "+", 2 }, { "-", 2 },
            { "*", 3 }, { "/", 3 },
            { "^", 4 },
            { "sqrt", 5 }, { "(", 0 }
        };
        foreach (string token in tokens)
        {
            if (double.TryParse(token, NumberStyles.Any, CultureInfo.InvariantCulture, out _))
            {
                output.Add(token);
            }
            else if (token == "sqrt")
            {
                stack.Push(token);
            }
            else if (token == "(")
            {
                stack.Push(token);
            }
            else if (token == ")")
            {
                while (stack.Peek() != "(")
                {
                    output.Add(stack.Pop());
                }
                stack.Pop();
                if (stack.Count > 0 && stack.Peek() == "sqrt")
                {
                    output.Add(stack.Pop());
                }
            }
            else
            {
                while (stack.Count > 0 && precedence[stack.Peek()] >= precedence[token])
                {
                    output.Add(stack.Pop());
                }
                stack.Push(token);
            }
        }
        while (stack.Count > 0)
        {
            output.Add(stack.Pop());
        }
        return output;
    }

    static double EvaluatePostfix(List<string> postfix)
    {
        Stack<double> stack = new Stack<double>();

        foreach (string token in postfix)
        {
            if (double.TryParse(token, NumberStyles.Any, CultureInfo.InvariantCulture, out double num))
            {
                stack.Push(num);
            }
            else if (token == "sqrt")
            {
                double operand = stack.Pop();
                stack.Push(Math.Sqrt(operand));
            }
            else
            {
                double b = stack.Pop();
                double a = stack.Pop();

                switch (token)
                {
                    case "+": stack.Push(a + b); break;
                    case "-": stack.Push(a - b); break;
                    case "*": stack.Push(a * b); break;
                    case "/":
                        if (b == 0) throw new DivideByZeroException();
                        stack.Push(a / b);
                        break;
                    case "^": stack.Push(Math.Pow(a, b)); break;
                    default: throw new ArgumentException($"Invalid operator: {token}");
                }
            }
        }
        return stack.Pop();
    }

    static void PerformAdvancedOperations()
    {
        while (true)
        {
            Console.Clear();
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("=== Advanced Operations ===");
            Console.ForegroundColor = ConsoleColor.Blue;
            Console.WriteLine("1.Power (x^y)");
            Console.WriteLine("2.Logarithm (log)");
            Console.WriteLine("3.Sine (sin)");
            Console.WriteLine("4.Cosine (cos)");
            Console.WriteLine("5.Tangent (tan)");
            Console.WriteLine("6.Factorial (x!)");
            Console.ForegroundColor = ConsoleColor.DarkBlue;
            Console.WriteLine("****************************");
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("\n7.The Menu");
            Console.WriteLine("8.View History");
            Console.WriteLine("9.Back to Home Page");
            Console.ForegroundColor = ConsoleColor.DarkRed;
            Console.WriteLine("10.Exit");
            Console.ResetColor();
            Console.Write("Enter the item number : ");
            string operation = Console.ReadLine();
            if (operation == "7") return;
            if (operation == "8")
            {
                History();
                continue;
            }
            if (operation == "9")
            {
                Main();
                return;
            }
            if (operation == "10") Environment.Exit(0);
            double result = 0;
            switch (operation)
            {
                case "1":
                    double[] powerNumbers = GetNumbers(2);
                    result = Math.Pow(powerNumbers[0], powerNumbers[1]);
                    Console.ForegroundColor = ConsoleColor.Green;
                    Console.WriteLine($"Result: {powerNumbers[0]}^{powerNumbers[1]} = {result}");
                    Console.ResetColor();
                    history.Add($"Advanced Operations - Power: {powerNumbers[0]}^{powerNumbers[1]} = {result}");
                    break;
                case "2":
                    Console.Write("Enter the number : ");
                    double logNum = GetValidDouble();
                    if (logNum <= 0)
                    {
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine("Cannot calculate logarithm of a non-positive number.");
                        Console.ResetColor();
                        continue;
                    }
                    Console.Write("Enter the base of the logarithm : ");
                    double logBase = GetValidDouble();
                    if (logBase <= 0 || logBase == 1)
                    {
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine("Invalid base for logarithm.");
                        Console.ResetColor();
                        continue;
                    }
                    result = Math.Log(logNum, logBase);
                    Console.ForegroundColor = ConsoleColor.Green;
                    Console.WriteLine($"Result: log{logBase}({logNum}) = {result}");
                    Console.ResetColor();
                    history.Add($"Advanced Operations - Logarithm: log{logBase}({logNum}) = {result}");
                    break;
                case "3":
                    Console.Write("Enter the angle in degrees : ");
                    double angleSin = GetValidDouble();
                    result = Math.Sin(angleSin * Math.PI / 180);
                    Console.ForegroundColor = ConsoleColor.Green;
                    Console.WriteLine($"Result: sin({angleSin}°) = {result}");
                    Console.ResetColor();
                    history.Add($"Advanced Operations - Sine: sin({angleSin}°) = {result}");
                    break;
                case "4":
                    Console.Write("Enter the angle in degrees : ");
                    double angleCos = GetValidDouble();
                    result = Math.Cos(angleCos * Math.PI / 180);
                    Console.ForegroundColor = ConsoleColor.Green;
                    Console.WriteLine($"Result: cos({angleCos}°) = {result}");
                    Console.ResetColor();
                    history.Add($"Advanced Operations - Cosine: cos({angleCos}°) = {result}");
                    break;
                case "5":
                    Console.Write("Enter the angle in degrees : ");
                    double angleTan = GetValidDouble();
                    result = Math.Tan(angleTan * Math.PI / 180);
                    Console.ForegroundColor = ConsoleColor.Green;
                    Console.WriteLine($"Result: tan({angleTan}°) = {result}");
                    Console.ResetColor();
                    history.Add($"Advanced Operations - Tangent: tan({angleTan}°) = {result}");
                    break;
                case "6":
                    Console.Write("Enter the number : ");
                    int factorialNum = GetValidInt();
                    if (factorialNum < 0)
                    {
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine("Cannot calculate factorial of a negative number.");
                        Console.ResetColor();
                        continue;
                    }
                    result = Factorial(factorialNum);
                    Console.ForegroundColor = ConsoleColor.Green;
                    Console.WriteLine($"Result: {factorialNum}! = {result}");
                    Console.ResetColor();
                    history.Add($"Advanced Operations - Factorial: {factorialNum}! = {result}");
                    break;
                default:
                    Console.ForegroundColor = ConsoleColor.DarkRed;
                    Console.WriteLine("Invalid choice..Please try again*_*");
                    Console.ResetColor();
                    break;
            }
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("\n1. Calculate again");
            Console.WriteLine("2. Back To Calculator");
            Console.WriteLine("3. View History");
            Console.WriteLine("4. Back to Home Page");
            Console.ForegroundColor = ConsoleColor.DarkRed;
            Console.WriteLine("5. Exit");
            Console.ResetColor();
            Console.Write("Enter the item number : ");
            string nextStep = Console.ReadLine();
            if (nextStep == "2") continue;
            if (nextStep == "3")
            {
                History();
                continue;
            }
            if (nextStep == "4")
            {
                Main();
                return;
            }
            if (nextStep == "5") Environment.Exit(0);
        }
    }

    static double Factorial(int n)
    {
        if (n == 0 || n == 1) return 1;
        return n * Factorial(n - 1);
    }

    static void History()
    {
        Console.Clear();
        Console.ForegroundColor = ConsoleColor.Cyan;
        Console.WriteLine("=== History ===");
        Console.ResetColor();
        if (history.Count == 0)
        {
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("\nNo history available.");
            Console.ResetColor();
        }
        else
        {
            foreach (var entry in history)
            {
                Console.WriteLine(entry);
            }
        }
        Console.ForegroundColor = ConsoleColor.Cyan;
        Console.WriteLine("\nPress any key to continue...");
        Console.ResetColor();
        Console.ReadKey();
    }

    static double GetValidDouble()
    {
        double result;
        while (!double.TryParse(Console.ReadLine(), out result))
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine("Invalid input. Please enter a valid number.");
            Console.ResetColor();
        }
        return result;
    }

    static int GetValidInt()
    {
        int result;
        while (!int.TryParse(Console.ReadLine(), out result))
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine("Invalid input. Please enter a valid integer.");
            Console.ResetColor();
        }
        return result;
    }

    static double[] GetNumbers(int count)
    {
        double[] numbers = new double[count];
        for (int i = 0; i < count; i++)
        {
            Console.Write($"Enter number {i + 1}: ");
            numbers[i] = GetValidDouble();
        }
        return numbers;
    }
}