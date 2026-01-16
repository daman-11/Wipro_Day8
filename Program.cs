using System;
/*Key Takeaway
• Property → Named access for individual attributes.
• Indexer → Array-like access for collections inside the class.*/
// this code demonstrates the use of properties and indexers in C#
class Employee
{
    // Properties (Named attributes)
    public string EmployeeName { get; set; }
    public int EmployeeId { get; set; }

    // Array to store monthly attendance
    private int[] attendance = new int[12];

    // Indexer (Collection-like access)
    public int this[int month]
    {
        get { return attendance[month]; }
        set { attendance[month] = value; }
    }
}

class Product
{
    // Properties
    public string ProductName { get; set; }
    public double Price { get; set; }

    // Array to store customer ratings
    private int[] ratings = new int[5];

    // Indexer
    public int this[int customerIndex]
    {
        get { return ratings[customerIndex]; }
        set { ratings[customerIndex] = value; }
    }
}

class Program
{
    static void Main()
    {
        // Employee example
        Employee emp = new Employee();
        emp.EmployeeName = "Daman";
        emp.EmployeeId = 101;

        emp[0] = 20; 
        emp[1] = 22; 

        Console.WriteLine("Employee Details:");
        Console.WriteLine($"Name: {emp.EmployeeName}");
        Console.WriteLine($"ID: {emp.EmployeeId}");
        Console.WriteLine($"January Attendance: {emp[0]} days");
        Console.WriteLine($"February Attendance: {emp[1]} days");

        Console.WriteLine();

        // Product example
        Product product = new Product();
        product.ProductName = "Laptop";
        product.Price = 75000;

        product[0] = 5; 
        product[1] = 4; 

        Console.WriteLine("Product Details:");
        Console.WriteLine($"Product Name: {product.ProductName}");
        Console.WriteLine($"Price: ₹{product.Price}");
        Console.WriteLine($"Customer 1 Rating: {product[0]}");
        Console.WriteLine($"Customer 2 Rating: {product[1]}");
    }
}
