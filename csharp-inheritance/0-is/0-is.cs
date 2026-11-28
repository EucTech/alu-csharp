using System;

/// <summary>Provides helper methods for inspecting objects.</summary>
public class Obj
{
    /// <summary>Returns true if the object is an int, otherwise false.</summary>
    /// <param name="obj">The object to check.</param>
    /// <returns>True if <paramref name="obj"/> is an int; otherwise false.</returns>
    public static bool IsOfTypeInt(object obj)
    {
        return obj is int;
    }
}
