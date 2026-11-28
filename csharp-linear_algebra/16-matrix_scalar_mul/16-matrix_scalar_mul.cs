using System;

/// <summary>Provides matrix math operations.</summary>
public class MatrixMath
{
    /// <summary>Multiplies a 2D or 3D matrix by a scalar.</summary>
    /// <param name="matrix">The matrix to scale.</param>
    /// <param name="scalar">The scalar to multiply by.</param>
    /// <returns>The scaled matrix, or a matrix containing -1 if the matrix is not 2x2 or 3x3.</returns>
    public static double[,] MultiplyScalar(double[,] matrix, double scalar)
    {
        if (matrix == null)
            return new double[,] { { -1 } };

        int size = matrix.GetLength(0);
        if ((size != 2 && size != 3) || matrix.GetLength(1) != size)
            return new double[,] { { -1 } };

        double[,] result = new double[size, size];
        for (int i = 0; i < size; i++)
            for (int j = 0; j < size; j++)
                result[i, j] = Math.Round(matrix[i, j] * scalar, 2);

        return result;
    }
}
