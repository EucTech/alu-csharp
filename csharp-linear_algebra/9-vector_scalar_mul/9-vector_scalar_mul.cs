using System;

/// <summary>Provides vector math operations.</summary>
public class VectorMath
{
    /// <summary>Multiplies a vector by a scalar.</summary>
    /// <param name="vector">The vector to scale.</param>
    /// <param name="scalar">The scalar to multiply by.</param>
    /// <returns>The scaled vector, or a vector containing -1 if the vector is not 2D or 3D.</returns>
    public static double[] Multiply(double[] vector, double scalar)
    {
        if (vector == null || (vector.Length != 2 && vector.Length != 3))
            return new double[] { -1 };

        double[] result = new double[vector.Length];
        for (int i = 0; i < vector.Length; i++)
            result[i] = Math.Round(vector[i] * scalar, 2);

        return result;
    }
}
