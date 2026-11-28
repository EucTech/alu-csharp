using System;

/// <summary>Provides matrix math operations.</summary>
public class MatrixMath
{
    /// <summary>Rotates the values of a 2x2 matrix by an angle in radians.</summary>
    /// <param name="matrix">The 2x2 matrix to rotate.</param>
    /// <param name="angle">The rotation angle in radians.</param>
    /// <returns>The rotated matrix, or a matrix containing -1 if the matrix is not 2x2.</returns>
    public static double[,] Rotate2D(double[,] matrix, double angle)
    {
        if (matrix == null || matrix.GetLength(0) != 2 || matrix.GetLength(1) != 2)
            return new double[,] { { -1 } };

        double cos = Math.Cos(angle);
        double sin = Math.Sin(angle);
        double[,] rotation = { { cos, -sin }, { sin, cos } };
        double[,] result = new double[2, 2];

        for (int i = 0; i < 2; i++)
            for (int j = 0; j < 2; j++)
                result[i, j] = Math.Round(matrix[i, 0] * rotation[0, j] + matrix[i, 1] * rotation[1, j], 2);

        return result;
    }
}
