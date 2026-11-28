using System;

/// <summary>Provides vector math operations.</summary>
public class VectorMath
{
    /// <summary>Calculates the cross product of two 3D vectors.</summary>
    /// <param name="vector1">The first vector.</param>
    /// <param name="vector2">The second vector.</param>
    /// <returns>The cross product, or a vector containing -1 if either vector is not 3D.</returns>
    public static double[] CrossProduct(double[] vector1, double[] vector2)
    {
        if (vector1 == null || vector2 == null || vector1.Length != 3 || vector2.Length != 3)
            return new double[] { -1 };

        return new double[]
        {
            Math.Round(vector1[1] * vector2[2] - vector1[2] * vector2[1], 2),
            Math.Round(vector1[2] * vector2[0] - vector1[0] * vector2[2], 2),
            Math.Round(vector1[0] * vector2[1] - vector1[1] * vector2[0], 2)
        };
    }
}
