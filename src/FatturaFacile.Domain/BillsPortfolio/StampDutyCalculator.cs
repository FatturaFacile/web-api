// <copyright file="StampDutyCalculator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.BillsPortfolio;

/// <summary>
/// Proportional stamp duty of the bills of exchange (Laravel "StampDutyCalculator"): a rate per mille on each started block of the
/// rounding unit of the amount. The rates come from the stamp rules table.
/// </summary>
public static class StampDutyCalculator
{
    /// <summary>The statutory duty of a bill.</summary>
    /// <param name="amount">The amount of the bill.</param>
    /// <param name="ratePerMille">The rate per mille.</param>
    /// <param name="roundingUnit">The block the duty is charged on, or zero for the exact amount.</param>
    /// <param name="minimum">The smallest duty.</param>
    /// <returns>The duty, rounded half up to the cent.</returns>
    public static decimal Expected(decimal amount, decimal ratePerMille, decimal roundingUnit, decimal minimum)
    {
        if (amount <= 0m || ratePerMille <= 0m)
        {
            return 0m;
        }

        var taxable = roundingUnit > 0m ? Math.Ceiling(amount / roundingUnit) * roundingUnit : amount;
        return Round(Math.Max(Round(taxable * ratePerMille / 1000m), minimum));
    }

    /// <summary>Tells whether the declared duty covers the statutory amount.</summary>
    /// <param name="expected">The statutory duty.</param>
    /// <param name="declared">The duty declared on the instrument.</param>
    /// <returns>The status.</returns>
    public static string Assess(decimal expected, decimal? declared)
    {
        var covered = declared is { } value && Round(value) >= expected;
        var status = covered ? StampStatuses.Regular : StampStatuses.Insufficient;
        return expected <= 0m ? StampStatuses.NotDue : status;
    }

    /// <summary>What is missing on the instrument, zero when regular.</summary>
    /// <param name="expected">The statutory duty.</param>
    /// <param name="declared">The duty declared on the instrument.</param>
    /// <returns>The shortfall.</returns>
    public static decimal Shortfall(decimal expected, decimal? declared) => Math.Max(0m, expected - Round(declared ?? 0m));

    /// <summary>Rounds half up to the cent.</summary>
    /// <param name="value">The value.</param>
    /// <returns>The rounded value.</returns>
    public static decimal Round(decimal value) => Math.Round(value, 2, MidpointRounding.AwayFromZero);
}
