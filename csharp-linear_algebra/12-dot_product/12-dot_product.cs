using System;

/// <summary>Provides vector math operations.</summary>
public class VectorMath
{
    /// <summary>Calculates the dot product of two 2D or two 3D vectors.</summary>
    /// <param name="vector1">The first vector.</param>
    /// <param name="vector2">The second vector.</param>
    /// <returns>The dot product, or -1 if the vectors are not both 2D or both 3D.</returns>
    public static double DotProduct(double[] vector1, double[] vector2)
    {
        if (vector1 == null || vector2 == null
            || (vector1.Length != 2 && vector1.Length != 3)
            || vector1.Length != vector2.Length)
            return -1;

        double result = 0;
        for (int i = 0; i < vector1.Length; i++)
            result += vector1[i] * vector2[i];

        return Math.Round(result, 2);
    }
}
