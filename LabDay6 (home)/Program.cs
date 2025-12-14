#region task 1
//using System;

//class Box<T>
//{
//    public T Value { get; set; }
//}

//class Program
//{
//    static void Main()
//    {
//        Box<int> intBox = new Box<int>();
//        intBox.Value = 10;
//        Console.WriteLine(intBox.Value);

//        Box<string> stringBox = new Box<string>();
//        stringBox.Value = "Hello";
//        Console.WriteLine(stringBox.Value);
//    }
//}
#endregion

#region task 2 
//using System;

//class Program
//{
//    static void Swap<T>(ref T a, ref T b)
//    {
//        T temp = a;
//        a = b;
//        b = temp;
//    }

//    static void Main()
//    {
//        int x = 5;
//        int y = 10;

//        Swap(ref x, ref y);
//        Console.WriteLine(x + " " + y);


//        string s1 = "A";
//        string s2 = "B";
//}   }   
#endregion


#region task 3
//using System;
//using System.Collections.Generic;

//class Program
//{
//    static bool ContainsValue<T>(List<T> list, T value)
//    {
//        foreach (T item in list)
//        {
//            if (item.Equals(value))
//            {
//                return true;
//            }
//        }
//        return false;
//    }

//    static void Main()
//    {
//        List<int> numbers = new List<int>() { 1, 2, 3, 4 };

//        bool result1 = ContainsValue(numbers, 3);
//        Console.WriteLine(result1);

//        List<string> names = new List<string>() { "Ali", "Veli" };

//        bool result2 = ContainsValue(names, "Ali");
//        Console.WriteLine(result2);
//    }
//}
#endregion


#region task 3.4
//using System;

//class Animal
//{
//    public string Name { get; set; }

//    public virtual void Speak()
//    {
//        Console.WriteLine("Animal makes a sound");
//    }
//}

//class Dog : Animal
//{
//    public override void Speak()
//    {
//        Console.WriteLine("Dog barks");
//    }
//}

//class Program
//{
//    static void Main()
//    {
//        Animal a = new Animal();
//        a.Name = "Unknown";
//        a.Speak();

//        Dog d = new Dog();
//        d.Name = "Rex";
//        d.Speak();
//    }
//}
#endregion

#region task 3.5
//using System;

//class Person
//{
//    public string Name;
//    public int Age;

//    public Person(string name, int age)
//    {
//        Name = name;
//        Age = age;
//    }
//}

//class Student : Person
//{
//    public int Grade;

//    public Student(string name, int age, int grade)
//        : base(name, age)
//    {
//        Grade = grade;
//    }
//}

//class Program
//{
//    static void Main()
//    {
//        Student s = new Student("Ali", 20, 3);
//        Console.WriteLine(s.Name + " " + s.Age + " " + s.Grade);
//    }
//}
#endregion

#region task 3.6
//using System;

//class Shape
//{
//    public virtual double Area()
//    {
//        return 0;
//    }
//}

//class Rectangle : Shape
//{
//    public double Width;
//    public double Height;

//    public Rectangle(double width, double height)
//    {
//        Width = width;
//        Height = height;
//    }

//    public override double Area()
//    {
//        return Width * Height;
//    }
//}

//class Program
//{
//    static void Main()
//    {
//        Rectangle r = new Rectangle(5, 4);
//        Console.WriteLine(r.Area());
//    }
//}
#endregion


#region task 3.7
//using System;

//class Vehicle
//{
//    public int Speed { get; set; }
//}

//class Car : Vehicle
//{
//    public void Drive()
//    {
//        Console.WriteLine("Car is driving with speed " + Speed);
//    }
//}

//class Motorcycle : Vehicle
//{
//    public void Drive()
//    {
//        Console.WriteLine("Motorcycle is driving with speed " + Speed);
//    }
//}

//class Program
//{
//    static void Main()
//    {
//        Car car = new Car();
//        car.Speed = 100;
//        car.Drive();

//        Motorcycle moto = new Motorcycle();
//        moto.Speed = 80;
//        moto.Drive();
//    }
//}
#endregion

#region task 3.8
//using System;

//class Employee
//{
//    public string Name { get; set; }
//    public double Salary { get; set; }
//}

//class Manager : Employee
//{
//    public double Bonus { get; set; }

//    public double GetTotalSalary()
//    {
//        return Salary + Bonus;
//    }
//}

//class Program
//{
//    static void Main()
//    {
//        Manager m = new Manager();
//        m.Name = "Ali";
//        m.Salary = 2000;
//        m.Bonus = 500;

//        Console.WriteLine(m.Name);
//        Console.WriteLine(m.GetTotalSalary());
//    }
//}
#endregion

#region task 3.9
//using System;

//enum OrderStatus
//{
//    Pending,
//    Approved,
//    Rejected
//}

//class Program
//{
//    static void Main()
//    {
//        Console.WriteLine("Enter order status:");
//        string input = Console.ReadLine();

//        OrderStatus status = (OrderStatus)Enum.Parse(typeof(OrderStatus), input);

//        switch (status)
//        {
//            case OrderStatus.Pending:
//                Console.WriteLine("Order is pending");
//                break;

//            case OrderStatus.Approved:
//                Console.WriteLine("Order approved");
//                break;

//            case OrderStatus.Rejected:
//                Console.WriteLine("Order rejected");
//                break;
//        }
//    }
//}
#endregion



#region task 3.10
//9nan 10cu sual eyni idi
#endregion

