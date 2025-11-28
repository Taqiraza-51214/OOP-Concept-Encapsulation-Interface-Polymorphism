// Encapsulation is an Object-Oriented Programming (OOP) concept 
// where we hide the internal data of a class and only 
// expose the required information through methods or properties.


//✔ It bundles data (variables) and behaviors (methods) into a single unit (class)
//✔ It protects data from direct access
//✔ Access is provided through getters/setters or properties

using System;
using static System.Runtime.InteropServices.JavaScript.JSType;

//public class Person
//{
//    private int age;   // Hidden field (Encapsulated)

//    public int Age
//    {
//        get { return age; }
//        set
//        {
//            if (value > 0)
//            {
//                age = value;
//            }
//            else
//            {
//                Console.WriteLine("Age must be greater than 0");
//            }
//        }
//    }
//}
//class Program
//{
//    public static void Main(string[] args)
//    {
//        Person p = new Person();
//        p.Age = 25;   // Valid
//        p.Age = -10;  // Shows validation message
//        Console.WriteLine(p.Age);  // Prints: 25

//    }
//}

//public class BankAccount
//{
//    private double balance;   // Encapsulated field

//    public double Balance
//    {
//        get { return balance; }  // Only read allowed publicly
//        private set             // Only class can modify it
//        {
//            if (value >= 0)
//            {
//                balance = value;
//            }
//        }
//    }

//    public BankAccount(double initialBalance)
//    {
//        if (initialBalance >= 0)
//            Balance = initialBalance;
//    }

//    public void Deposit(double amount)
//    {
//        if (amount > 0)
//        {
//            Balance += amount;
//        }
//    }

//    public void Withdraw(double amount)
//    {
//        if (amount > 0 && amount <= Balance)
//        {
//            Balance -= amount;
//        }
//        else
//        {
//            Console.WriteLine("Invalid withdrawal amount.");
//        }
//    }
//}
//class Program
//{
//    public static void Main(string[] args)
//    {
//        BankAccount account = new BankAccount(1000);

//        account.Deposit(500);         // Balance becomes 1500
//        account.Withdraw(300);        // Balance becomes 1200

//        Console.WriteLine(account.Balance);  // Output: 1200

//        // account.Balance = -500;  // ❌ Error — cannot set directly

//    }
//}

// Polymorphism

//Polymorphism means “many forms.”
//In OOP, polymorphism allows the same method name to behave differently depending on the object that calls it.
// Polymorphism allows the same method to perform different tasks depending on the object.
// It makes the code flexible, maintainable, and reusable.
//✔ Same method
//✔ Different behavior
//✔ Based on object type

//Why?
//  To write flexible and reusable code
// To achieve runtime flexibility
// Reduces code duplication
// Improves maintainability


//Runtime Polymorphism (Method Overriding)
public class Animal
{
    public virtual void MakeSound()
    {
        Console.WriteLine("Animal makes a sound");
    }
}

public class Dog : Animal
{
    public override void MakeSound()
    {
        Console.WriteLine("Dog barks");
    }
}

public class Cat : Animal
{
    public override void MakeSound()
    {
        Console.WriteLine("Cat meows");
    }
}
class Program
{
    public static void Main(string[] args)
    {
        Animal animal;

        animal = new Dog();
        animal.MakeSound();   // Output: Dog barks

        animal = new Cat();
        animal.MakeSound();   // Output: Cat meows

    }
}

//Compile-time Polymorphism (Method Overloading)
public class Calculator
{
    public int Add(int a, int b)
    {
        return a + b;
    }

    public double Add(double a, double b)
    {
        return a + b;
    }

    public int Add(int a, int b, int c)
    {
        return a + b + c;
    }
}
class Program2
{
    public static void Main(string[] args)
    {
        Calculator calc = new Calculator();

        Console.WriteLine(calc.Add(5, 3));         // 8
        Console.WriteLine(calc.Add(2.5, 3.5));     // 6.0
        Console.WriteLine(calc.Add(1, 2, 3));      // 6

    }
}

// Abstraction
// Abstraction is an OOP concept where we show only the essential
// features of an object and hide unnecessary details.

//  Why do we use Abstraction?
//  To reduce complexity
//  To hide implementation details
//  To provide a clear structure
//  To improve security
//  To enforce rules

public abstract class Shape
{
    public abstract double CalculateArea();  // Only definition (no body)
}

public class Circle : Shape
{
    private double radius;

    public Circle(double radius)
    {
        this.radius = radius;
    }

    public override double CalculateArea()
    {
        return 3.14 * radius * radius;
    }
}

public class Rectangle : Shape
{
    private double width;
    private double height;

    public Rectangle(double width, double height)
    {
        this.width = width;
        this.height = height;
    }

    public override double CalculateArea()
    {
        return width * height;
    }
}
class Program3
{
    public static void Main(string[] args)
    {
        Shape s1 = new Circle(5);
        Shape s2 = new Rectangle(4, 6);

        Console.WriteLine(s1.CalculateArea());  // Area of Circle
        Console.WriteLine(s2.CalculateArea());  // Area of Rectangle

    }
}

// Interface 

// An interface in C# is a contract that contains only method signatures,
// properties, or events — no implementation.

//✔ It tells what a class must do
// ❌ It does not define how to do it

//Any class that implements an interface must provide
//its own implementation of all methods inside the interface.

//why?
//To achieve abstraction
// To support multiple inheritance
// To enforce rules
// To write flexible and loosely-coupled code
// Used in dependency injection & clean architecture

public interface IVehicle
{
    void Start();
    void Stop();
}
public class Car : IVehicle
{
    public void Start()
    {
        Console.WriteLine("Car started");
    }

    public void Stop()
    {
        Console.WriteLine("Car stopped");
    }
}

public class Bike : IVehicle
{
    public void Start()
    {
        Console.WriteLine("Bike started");
    }

    public void Stop()
    {
        Console.WriteLine("Bike stopped");
    }
}
class Program4
{
    public static void Main(string[] args)
    {
        IVehicle vehicle = new Car();
        vehicle.Start();  // Car started

        vehicle = new Bike();
        vehicle.Start();  // Bike started

    }
}

// 2nd example
public interface IPayment
{
    void Pay(double amount);
}
public class CreditCard : IPayment
{
    public void Pay(double amount)
    {
        Console.WriteLine($"Paid {amount} using Credit Card");
    }
}

public class PayPal : IPayment
{
    public void Pay(double amount)
    {
        Console.WriteLine($"Paid {amount} using PayPal");
    }
}
class Program5
{
    public static void Main(string[] args)
    {
        IPayment payment = new CreditCard();
        payment.Pay(500);

        payment = new PayPal();
        payment.Pay(300);

    }
}