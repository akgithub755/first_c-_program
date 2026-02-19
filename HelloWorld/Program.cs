/// <summary>
/// This is a simple C# program that prints "Hello World" to the console.
/// </summary>
using System;
using System.Xml.Serialization;

class Program
{
    static void Main(string[] args) // Execution starts from main method
    {   
        Console.WriteLine("Hello World!"); // Printing "Hello World!" to the console
        // LearnVariables(); // Calling the LearnVariables method to demonstrate variable usage()
        // LearnDataTypes();
        LearnOperators();
    }

    static void LearnVariables()
    {
        int age = 24; // Declaring an integer variable named age and assigning it the value 24
        string name = "Arun"; // Declaring a string variable named name and assigning it the value "Arun""
        Console.WriteLine("Hello World! My name is " + name + " and I am " + age + " years old."); 
        // Printing a message to the console that includes the name and age variables

        var city = "Delhi"; // Implicitly declaring a variable named city and assigning it the value "Delhi"
        Console.WriteLine(city); // Printing the value of the city variable to the console
        city = "Mumbai"; // Reassigning the value of the city variable to "Mumbai"
        Console.WriteLine(city);

    }

    static void LearnDataTypes()
    {
        int myInt = 42; // Declaring an integer variable named myInt and assigning it the value 42
        double myDouble = 3.14; // Declaring a double variable named myDouble and assigning it the value 3.14
        bool myBool = true; // Declaring a boolean variable named myBool and assigning it the value true
        char myChar = 'A'; // Declaring a char variable named myChar and assigning it the value 'A'
        string myString = "Hello"; // Declaring a string variable named myString and assigning it the value "Hello"

        Console.WriteLine("Integer: " + myInt); // Printing the value of myInt to the console
        Console.WriteLine("Double: " + myDouble); // Printing the value of myDouble to the console
        Console.WriteLine("Boolean: " + myBool); // Printing the value of myBool to the console
        Console.WriteLine("Character: " + myChar); // Printing the value of myChar to the console
        Console.WriteLine("String: " + myString); // Printing the value of myString to the console
    }

    static void LearnOperators()
    {
        // assignment operator
        int a, b;
        a = 10;
        Console.WriteLine("a = {0}", a);
        b = a;
        Console.WriteLine("b = {0}", b);

        // arithmetic operators
        int x = 15, y = 4;
        Console.WriteLine("x + y = {0}", x + y); // Addition
        Console.WriteLine("x - y = {0}", x - y); // Subtraction
        Console.WriteLine("x * y = {0}", x * y); // Multiplication
        Console.WriteLine("x / y = {0}", x / y); // Division
        Console.WriteLine("x % y = {0}", x % y); // Modulus

        // comparison/relational operators
        Console.WriteLine("x == y: {0}", x == y); // Equality
        Console.WriteLine("x != y: {0}", x != y); // Inequality
        Console.WriteLine("x > y: {0}", x > y); // Greater than
        Console.WriteLine("x < y: {0}", x < y); // Less than
        Console.WriteLine("x >= y: {0}", x >= y); // Greater than
        Console.WriteLine("x <= y: {0}", x <= y); // Less than or equal to
        
        // logical operators
        bool p = true, q = false;
        Console.WriteLine("p && q: {0}", p && q); // Logical AND

        bool result;
        int m = 10, n = 20;
        result = (m == n) || (m < n); // Logical OR
        Console.WriteLine("result: {0}", result);

        // ternary operator
        int num = 5;
        string parity;

        parity = (num % 2 == 0) ? "even" : "odd";
        Console.WriteLine("The number {0} is {1}", num, parity);
    }
    
}   
