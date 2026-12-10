// <copyright file="IndexationMath.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.RecurringContracts;

namespace FatturaFacile.Application.RecurringContracts.Common;

/// <summary>
/// The arithmetic of a price indexation (Laravel "IndexationAdjustmentEngine"): like the PHP "bcmath" functions, every quotient and
/// product is truncated, so the new prices match the old application to the last digit.
/// </summary>
public static class IndexationMath
{
    private const decimal Hundred = 100m;
    private const int PercentScale = 4;
    private const int RatioScale = 6;

    /// <summary>Computes the change a rate causes under a clause.</summary>
    /// <param name="clause">The clause.</param>
    /// <param name="targetValue">The index value of the rate.</param>
    /// <returns>The raw and the applied change.</returns>
    /// <exception cref="ArgumentOutOfRangeException">The base index value of the clause is not greater than zero.</exception>
    public static IndexationDelta Compute(ContractIndexationClause clause, decimal targetValue)
    {
        ArgumentNullException.ThrowIfNull(clause);
        var baseValue = clause.BaseIndexValue;
        if (baseValue <= 0m)
        {
            throw new ArgumentOutOfRangeException(nameof(clause), baseValue, "Base index value must be greater than zero.");
        }

        var difference = ContractAmounts.Truncate(targetValue - baseValue, RatioScale);
        var raw = ContractAmounts.Truncate(ContractAmounts.Truncate(difference / baseValue, RatioScale) * Hundred, PercentScale);
        var applied = ContractAmounts.Truncate(raw * ContractAmounts.Truncate(clause.PassThroughPercent / Hundred, PercentScale), PercentScale);
        if (clause.FloorPercent is { } floor && applied < floor)
        {
            applied = floor;
        }

        if (clause.CapPercent is { } cap && applied > cap)
        {
            applied = cap;
        }

        return new IndexationDelta(raw, applied, baseValue, targetValue);
    }

    /// <summary>Gets the multiplier that applies a change in percent to a price.</summary>
    /// <param name="appliedPercent">The change in percent.</param>
    /// <returns>One plus the change, truncated to six decimals.</returns>
    public static decimal Factor(decimal appliedPercent) => 1m + ContractAmounts.Truncate(appliedPercent / Hundred, RatioScale);

    /// <summary>Gets the price after an indexation.</summary>
    /// <param name="unitPrice">The price before.</param>
    /// <param name="factor">The multiplier, see <see cref="Factor"/>.</param>
    /// <returns>The new price, truncated to four decimals.</returns>
    public static decimal Reprice(decimal unitPrice, decimal factor) => ContractAmounts.Truncate(unitPrice * factor, PercentScale);
}
