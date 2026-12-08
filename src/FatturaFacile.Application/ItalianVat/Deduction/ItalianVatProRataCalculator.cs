// <copyright file="ItalianVatProRataCalculator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ItalianVat.Deduction;

/// <summary>
/// The pro-rata of deduction (art. 19 c. 5 and 19-bis DPR 633/1972): the operations that give the right to deduct over all
/// the operations of the year, rounded up to the next whole number.
/// </summary>
public static class ItalianVatProRataCalculator
{
    private const int Full = 100;

    private const decimal Precision = 100_000_000m;

    /// <summary>Calculates the percentage. Without operations nothing was exempt, so everything is deductible.</summary>
    /// <param name="deductibleOperations">The operations that give the right to deduct.</param>
    /// <param name="totalOperations">All the operations.</param>
    /// <returns>The percentage, from 0 to 100.</returns>
    /// <exception cref="FatturaFacile.Domain.Exceptions.BusinessRuleViolationException">The operations are inconsistent.</exception>
    public static int Percentage(decimal deductibleOperations, decimal totalOperations)
    {
        if (totalOperations <= 0m)
        {
            return Full;
        }

        if (deductibleOperations < 0m || deductibleOperations > totalOperations)
        {
            throw ItalianVatRefusals.ProRataInconsistent();
        }

        var ratio = deductibleOperations * Full / totalOperations;
        var whole = Math.Truncate(ratio);

        // A remainder beyond the eighth decimal is the noise of the division, not a reason to round up.
        var remainder = Math.Truncate((ratio - whole) * Precision);
        return (int)Math.Min(Full, remainder > 0m ? whole + 1 : whole);
    }
}
