using System;
using System.Reflection;

/// <summary>Provides helper methods for inspecting objects.</summary>
public class Obj
{
    /// <summary>Prints the names of the available properties and methods of an object.</summary>
    /// <param name="myObj">The object to inspect.</param>
    public static void Print(object myObj)
    {
        TypeInfo type = myObj.GetType().GetTypeInfo();

        Console.WriteLine("{0} Properties:", type.Name);
        foreach (PropertyInfo property in type.GetProperties())
            Console.WriteLine(property.Name);

        Console.WriteLine("{0} Methods:", type.Name);
        foreach (MethodInfo method in type.GetMethods())
            Console.WriteLine(method.Name);
    }
}
