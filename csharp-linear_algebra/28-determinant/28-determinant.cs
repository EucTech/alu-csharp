using System;

/// <summary>Provides matrix math operations.</summary>
public class MatrixMath
{
    /// <summary>Calculates the determinant of a 2x2 or 3x3 matrix.</summary>
    /// <param name="matrix">The matrix to evaluate.</param>
    /// <returns>The determinant rounded to the nearest hundredth, or -1 if the matrix is not 2x2 or 3x3.</returns>
    public static double Determinant(double[,] matrix)
    {
        if (matrix == null)
            return -1;

        int size = matrix.GetLength(0);
        if (matrix.GetLength(1) != size)
            return -1;

        if (size == 2)
            return Math.Round(matrix[0, 0] * matrix[1, 1] - matrix[0, 1] * matrix[1, 0], 2);

        if (size == 3)
        {
            double a = matrix[0, 0], b = matrix[0, 1], c = matrix[0, 2];
            double d = matrix[1, 0], e = matrix[1, 1], f = matrix[1, 2];
            double g = matrix[2, 0], h = matrix[2, 1], i = matrix[2, 2];
            return Math.Round(a * (e * i - f * h) - b * (d * i - f * g) + c * (d * h - e * g), 2);
        }

        return -1;
    }
}
