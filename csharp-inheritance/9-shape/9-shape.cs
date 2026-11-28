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

/// <summary>Represents a rectangle shape.</summary>
public class Rectangle : Shape
{
    // Stores the width of the rectangle.
    private int width;

    // Stores the height of the rectangle.
    private int height;

    /// <summary>Gets or sets the width of the rectangle.</summary>
    /// <exception cref="ArgumentException">Thrown when the value is negative.</exception>
    public int Width
    {
        get { return width; }
        set
        {
            if (value < 0)
                throw new ArgumentException("Width must be greater than or equal to 0");
            width = value;
        }
    }

    /// <summary>Gets or sets the height of the rectangle.</summary>
    /// <exception cref="ArgumentException">Thrown when the value is negative.</exception>
    public int Height
    {
        get { return height; }
        set
        {
            if (value < 0)
                throw new ArgumentException("Height must be greater than or equal to 0");
            height = value;
        }
    }

    /// <summary>Calculates the area of the rectangle.</summary>
    /// <returns>The width multiplied by the height.</returns>
    public new int Area()
    {
        return width * height;
    }

    /// <summary>Returns a string describing the rectangle.</summary>
    /// <returns>A string in the format [Rectangle] width / height.</returns>
    public override string ToString()
    {
        return $"[Rectangle] {width} / {height}";
    }
}

/// <summary>Represents a square, a rectangle with equal sides.</summary>
public class Square : Rectangle
{
    // Stores the side length of the square.
    private int size;

    /// <summary>Gets or sets the side length of the square, also setting its width and height.</summary>
    /// <exception cref="ArgumentException">Thrown when the value is negative.</exception>
    public int Size
    {
        get { return size; }
        set
        {
            if (value < 0)
                throw new ArgumentException("Size must be greater than or equal to 0");
            size = value;
            Width = value;
            Height = value;
        }
    }

    /// <summary>Returns a string describing the square.</summary>
    /// <returns>A string in the format [Square] size / size.</returns>
    public override string ToString()
    {
        return $"[Square] {size} / {size}";
    }
}
