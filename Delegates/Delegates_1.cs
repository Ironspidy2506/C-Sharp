using System;

public delegate void HelloFunctionDelegate(string message) ;

public class HelloWorld
{
    public static void Main(string[] args)
    {
        // Delegate is a type safe function pointer, that calls a function when invoked
        // Reason of using Delegate: Code Flexibility

        // Creating instance of the delegate and pass the function name
        HelloFunctionDelegate del = new HelloFunctionDelegate(Hello);
        del("Hello from delegate");

        // The signature of the delegate should match with the signature of the function it points to, it means same return type for both that makes it type safe function pointer
    }

    public static void Hello(string msg) {
        Console.WriteLine(msg);
    }
}