// File: Program.cs
using System;

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("=== Inheritance and Method Overriding ===");
        Animal generic = new Animal();
        Animal dog = new Dog();
        Animal cat = new Cat();
        generic.MakeSound();
        dog.MakeSound();
        cat.MakeSound();

        Console.WriteLine("\n=== Abstract Classes and Methods ===");
        Shape circle = new Circle(5);
        Shape rectangle = new Rectangle(4, 6);
        Console.WriteLine($"Area of Circle: {circle.GetArea():F2}");
        Console.WriteLine($"Area of Rectangle: {rectangle.GetArea():F2}");

        Console.WriteLine("\n=== Interfaces ===");
        IMovable car = new Car();
        IMovable bicycle = new Bicycle();
        car.Move();
        bicycle.Move();
    }
}
