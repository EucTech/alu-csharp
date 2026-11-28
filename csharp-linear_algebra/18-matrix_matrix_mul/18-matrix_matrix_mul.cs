using System;

/// <summary>Provides matrix math operations.</summary>
public class MatrixMath
{
    /// <summary>Multiplies two matrices.</summary>
    /// <param name="matrix1">The left matrix.</param>
    /// <param name="matrix2">The right matrix.</param>
    /// <returns>The product, or a matrix containing -1 if the matrices cannot be multiplied.</returns>
    public static double[,] Multiply(double[,] matrix1, double[,] matrix2)
    {
        if (matrix1 == null || matrix2 == null || matrix1.Length == 0 || matrix2.Length == 0
            || matrix1.GetLength(1) != matrix2.GetLength(0))
            return new double[,] { { -1 } };

        int rows = matrix1.GetLength(0);
        int shared = matrix1.GetLength(1);
        int cols = matrix2.GetLength(1);
        double[,] result = new double[rows, cols];

        for (int i = 0; i < rows; i++)
            for (int j = 0; j < cols; j++)
            {
                double sum = 0;
                for (int k = 0; k < shared; k++)
                    sum += matrix1[i, k] * matrix2[k, j];
                result[i, j] = Math.Round(sum, 2);
            }

        return result;
    }
}
