using System;

/// <summary>Provides matrix math operations.</summary>
public class MatrixMath
{
    /// <summary>Transposes a matrix of any size.</summary>
    /// <param name="matrix">The matrix to transpose.</param>
    /// <returns>The transposed matrix, or an empty matrix if the input is empty.</returns>
    public static double[,] Transpose(double[,] matrix)
    {
        if (matrix == null || matrix.Length == 0)
            return new double[0, 0];

        int rows = matrix.GetLength(0);
        int cols = matrix.GetLength(1);
        double[,] result = new double[cols, rows];

        for (int i = 0; i < rows; i++)
            for (int j = 0; j < cols; j++)
                result[j, i] = matrix[i, j];

        return result;
    }
}
