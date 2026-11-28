using System;

/// <summary>Provides vector math operations.</summary>
public class VectorMath
{
    /// <summary>Calculates the length of a 2D or 3D vector.</summary>
    /// <param name="vector">The vector to measure.</param>
    /// <returns>The length rounded to the nearest hundredth, or -1 if the vector is not 2D or 3D.</returns>
    public static double Magnitude(double[] vector)
    {
        if (vector == null || (vector.Length != 2 && vector.Length != 3))
            return -1;

        double sum = 0;
        foreach (double component in vector)
            sum += component * component;

        return Math.Round(Math.Sqrt(sum), 2);
    }
}
