// <copyright file="StatutoryThresholds.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.StatutoryFinancials;

/// <summary>Three size thresholds. Statutory figures: check them against the law in force before the deposit.</summary>
/// <param name="TotalAssets">The total assets.</param>
/// <param name="Revenue">The revenue.</param>
/// <param name="Employees">The average employees.</param>
public sealed record StatutoryThresholds(decimal TotalAssets, decimal Revenue, int Employees)
{
    /// <summary>Gets the thresholds the figures exceed.</summary>
    /// <param name="metrics">The size figures.</param>
    /// <returns>The names of the exceeded thresholds.</returns>
    public IReadOnlyList<string> ExceededBy(EntityMetricsDto metrics)
    {
        ArgumentNullException.ThrowIfNull(metrics);
        var exceeded = new List<string>();
        if (SfMoney.Parse(metrics.TotalAssets) > TotalAssets)
        {
            exceeded.Add("total_assets");
        }

        if (SfMoney.Parse(metrics.Revenue) > Revenue)
        {
            exceeded.Add("revenue");
        }

        if (SfMoney.Parse(metrics.AverageEmployees) > Employees)
        {
            exceeded.Add("average_employees");
        }

        return exceeded;
    }

    /// <summary>Gets the thresholds as answered by the API.</summary>
    /// <returns>The limits.</returns>
    public EligibilityLimitsDto ToLimits() => new(SfMoney.Text(TotalAssets), SfMoney.Text(Revenue), Employees);
}
