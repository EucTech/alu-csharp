using System;

/// <summary>Provides matrix math operations.</summary>
public class MatrixMath
{
    /// <summary>Shears a 2x2 matrix by a factor in the X or Y direction.</summary>
    /// <param name="matrix">The 2x2 matrix to shear.</param>
    /// <param name="direction">The shear direction, 'x' or 'y'.</param>
    /// <param name="factor">The shear factor.</param>
    /// <returns>The sheared matrix, or a matrix containing -1 if the matrix is not 2x2 or the direction is invalid.</returns>
    public static double[,] Shear2D(double[,] matrix, char direction, double factor)
    {
        if (matrix == null || matrix.GetLength(0) != 2 || matrix.GetLength(1) != 2)
            return new double[,] { { -1 } };

        double[,] shear;
        if (direction == 'x')
            shear = new double[,] { { 1, factor }, { 0, 1 } };
        else if (direction == 'y')
            shear = new double[,] { { 1, 0 }, { factor, 1 } };
        else
            return new double[,] { { -1 } };

        double[,] result = new double[2, 2];
        for (int i = 0; i < 2; i++)
            for (int j = 0; j < 2; j++)
                result[i, j] = Math.Round(matrix[i, 0] * shear[0, j] + matrix[i, 1] * shear[1, j], 2);

        return result;
    }
}
