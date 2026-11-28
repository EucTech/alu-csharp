using System;

/// <summary>Provides helper methods for inspecting types.</summary>
public class Obj
{
    /// <summary>Returns true if derivedType inherits from baseType and is not baseType itself.</summary>
    /// <param name="derivedType">The type to check.</param>
    /// <param name="baseType">The base type to compare against.</param>
    /// <returns>True if <paramref name="derivedType"/> is a strict subclass of <paramref name="baseType"/>; otherwise false.</returns>
    public static bool IsOnlyASubclass(Type derivedType, Type baseType)
    {
        return derivedType.IsSubclassOf(baseType);
    }
}
