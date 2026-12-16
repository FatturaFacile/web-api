// <copyright file="LinearSystemSolver.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.IndustrialCosting.Common;

namespace FatturaFacile.Application.IndustrialCosting.Allocation;

/// <summary>Gaussian elimination with partial pivoting for the small dense systems of the reciprocal allocation.</summary>
internal static class LinearSystemSolver
{
    private const decimal Epsilon = 0.000000000001m;

    /// <summary>Solves A·x = b.</summary>
    /// <param name="matrix">The square coefficient matrix, changed in place.</param>
    /// <param name="values">The known terms, changed in place.</param>
    /// <returns>The solution.</returns>
    public static decimal[] Solve(decimal[][] matrix, decimal[] values)
    {
        ArgumentNullException.ThrowIfNull(matrix);
        ArgumentNullException.ThrowIfNull(values);
        var count = values.Length;
        for (var column = 0; column < count; column++)
        {
            Pivot(matrix, values, column);
            Eliminate(matrix, values, column);
        }

        var solution = new decimal[count];
        for (var row = count - 1; row >= 0; row--)
        {
            var sum = values[row];
            for (var column = row + 1; column < count; column++)
            {
                sum -= matrix[row][column] * solution[column];
            }

            solution[row] = sum / matrix[row][row];
        }

        return solution;
    }

    private static void Pivot(decimal[][] matrix, decimal[] values, int column)
    {
        var pivot = column;
        for (var row = column + 1; row < values.Length; row++)
        {
            if (Math.Abs(matrix[row][column]) > Math.Abs(matrix[pivot][column]))
            {
                pivot = row;
            }
        }

        if (Math.Abs(matrix[pivot][column]) < Epsilon)
        {
            throw IndustrialCostingErrors.SingularMatrix();
        }

        (matrix[pivot], matrix[column]) = (matrix[column], matrix[pivot]);
        (values[pivot], values[column]) = (values[column], values[pivot]);
    }

    private static void Eliminate(decimal[][] matrix, decimal[] values, int column)
    {
        for (var row = column + 1; row < values.Length; row++)
        {
            var factor = matrix[row][column] / matrix[column][column];
            if (factor == 0m)
            {
                continue;
            }

            for (var k = column; k < values.Length; k++)
            {
                matrix[row][k] -= factor * matrix[column][k];
            }

            values[row] -= factor * values[column];
        }
    }
}
