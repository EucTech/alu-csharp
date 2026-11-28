using System;

/// <summary>Provides helper methods for inspecting objects.</summary>
public class Obj
{
    /// <summary>Returns true if the object is an instance of, or inherits from, Array.</summary>
    /// <param name="obj">The object to check.</param>
    /// <returns>True if <paramref name="obj"/> is an Array or derives from it; otherwise false.</returns>
    public static bool IsInstanceOfArray(object obj)
    {
        return obj is Array;
    }
}
