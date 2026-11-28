using System;

/// <summary>Provides vector math operations.</summary>
public class VectorMath
{
    /// <summary>Adds two vectors of the same size.</summary>
    /// <param name="vector1">The first vector.</param>
    /// <param name="vector2">The second vector.</param>
    /// <returns>The sum of the vectors, or a vector containing -1 if they are not both 2D or both 3D.</returns>
    public static double[] Add(double[] vector1, double[] vector2)
    {
        if (vector1 == null || vector2 == null
            || (vector1.Length != 2 && vector1.Length != 3)
            || vector1.Length != vector2.Length)
            return new double[] { -1 };

        double[] result = new double[vector1.Length];
        for (int i = 0; i < vector1.Length; i++)
            result[i] = Math.Round(vector1[i] + vector2[i], 2);

        return result;
    }
}
