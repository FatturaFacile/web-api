// <copyright file="VarianceCalculator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.IndustrialCosting.Allocation;

/// <summary>Splits the difference between actual and standard cost (Laravel "VarianceCalculator").</summary>
public static class VarianceCalculator
{
    /// <summary>Decomposes the variance of a center.</summary>
    /// <param name="actualCost">The actual cost.</param>
    /// <param name="actualHours">The actual hours.</param>
    /// <param name="standardHoursAllowed">The standard hours allowed.</param>
    /// <param name="normalHours">The normal capacity.</param>
    /// <param name="standardRate">The standard hourly rate.</param>
    /// <param name="fixedPool">The fixed costs.</param>
    /// <returns>The variances.</returns>
    public static Variances Decompose(decimal actualCost, decimal actualHours, decimal standardHoursAllowed, decimal normalHours, decimal standardRate, decimal fixedPool)
    {
        var actualRate = actualHours > 0m ? actualCost / actualHours : 0m;
        var standardFixedRate = normalHours > 0m ? fixedPool / normalHours : 0m;
        return new Variances(
            Math.Round((actualRate - standardRate) * actualHours, 4, MidpointRounding.AwayFromZero),
            Math.Round((actualHours - standardHoursAllowed) * standardRate, 4, MidpointRounding.AwayFromZero),
            Math.Round((normalHours - actualHours) * standardFixedRate, 4, MidpointRounding.AwayFromZero),
            Math.Round(actualRate, 6, MidpointRounding.AwayFromZero));
    }
}
