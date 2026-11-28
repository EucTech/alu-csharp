using System;

/// <summary>Provides matrix math operations.</summary>
public class MatrixMath
{
    /// <summary>Calculates the inverse of a 2x2 matrix.</summary>
    /// <param name="matrix">The 2x2 matrix to invert.</param>
    /// <returns>The inverse rounded to the nearest hundredth, or a matrix containing -1 if the matrix is not 2x2 or not invertible.</returns>
    public static double[,] Inverse2D(double[,] matrix)
    {
        if (matrix == null || matrix.GetLength(0) != 2 || matrix.GetLength(1) != 2)
            return new double[,] { { -1 } };

        double a = matrix[0, 0], b = matrix[0, 1];
        double c = matrix[1, 0], d = matrix[1, 1];
        double det = a * d - b * c;

        if (det == 0)
            return new double[,] { { -1 } };

        return new double[,]
        {
            { Math.Round(d / det, 2), Math.Round(-b / det, 2) },
            { Math.Round(-c / det, 2), Math.Round(a / det, 2) }
        };
    }
}
