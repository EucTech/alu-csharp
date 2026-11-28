using System;

/// <summary>Represents a geometric shape.</summary>
public class Shape
{
    /// <summary>Calculates the area of the shape.</summary>
    /// <returns>The area of the shape.</returns>
    /// <exception cref="NotImplementedException">Always thrown because a base shape has no area.</exception>
    public virtual int Area()
    {
        throw new NotImplementedException("Area() is not implemented");
    }
}
