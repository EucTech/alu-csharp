using System;

/// <summary>Provides matrix math operations.</summary>
public class MatrixMath
{
    /// <summary>Adds two 2D or two 3D matrices.</summary>
    /// <param name="matrix1">The first matrix.</param>
    /// <param name="matrix2">The second matrix.</param>
    /// <returns>The sum of the matrices, or a matrix containing -1 if they are not both 2x2 or both 3x3.</returns>
    public static double[,] Add(double[,] matrix1, double[,] matrix2)
    {
        if (matrix1 == null || matrix2 == null)
            return new double[,] { { -1 } };

        int size = matrix1.GetLength(0);
        if ((size != 2 && size != 3) || matrix1.GetLength(1) != size
            || matrix2.GetLength(0) != size || matrix2.GetLength(1) != size)
            return new double[,] { { -1 } };

        double[,] result = new double[size, size];
        for (int i = 0; i < size; i++)
            for (int j = 0; j < size; j++)
                result[i, j] = Math.Round(matrix1[i, j] + matrix2[i, j], 2);

        return result;
    }
}
