// <copyright file="CountVarianceMath.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Inventory;

namespace FatturaFacile.Application.Inventory.Counts;

/// <summary>
/// The variance rules of a count (the legacy "CountVarianceMath"): the percentage of a difference, when a line goes back for a recount
/// and the approval level a set of differences calls for.
/// </summary>
public static class CountVarianceMath
{
    /// <summary>
    /// Gets the difference of a count as a percentage of the system quantity.
    /// </summary>
    /// <param name="systemQuantity">The quantity the system expects.</param>
    /// <param name="countedQuantity">The quantity found.</param>
    /// <returns>The percentage (two decimals), 0 when both are zero, or <see langword="null"/> when something was found where nothing was expected.</returns>
    public static decimal? Percentage(decimal systemQuantity, decimal countedQuantity)
    {
        decimal? emptyBase = countedQuantity == 0m ? 0m : null;
        return systemQuantity == 0m ? emptyBase : Math.Round(Math.Abs(countedQuantity - systemQuantity) * 100m / Math.Abs(systemQuantity), 2, MidpointRounding.AwayFromZero);
    }

    /// <summary>
    /// Tells whether a counted line must be counted again.
    /// </summary>
    /// <param name="policy">The counting policy.</param>
    /// <param name="varianceValue">The value of the difference.</param>
    /// <param name="percentage">The percentage of the difference, or <see langword="null"/> when undefined.</param>
    /// <param name="nothingExpected">Whether the system expected nothing.</param>
    /// <param name="recountsDone">The recounts already done.</param>
    /// <returns><see langword="true"/> when the line goes back for a recount.</returns>
    public static bool RecountDue(InventoryCountPolicy policy, decimal varianceValue, decimal? percentage, bool nothingExpected, int recountsDone)
    {
        ArgumentNullException.ThrowIfNull(policy);
        return recountsDone < policy.MaxRecountRounds
            && Exceeds(policy.RecountThresholdPercent, policy.RecountThresholdValue, percentage, varianceValue, nothingExpected);
    }

    /// <summary>
    /// Gets the approval level the differences of a count call for.
    /// </summary>
    /// <param name="policy">The counting policy.</param>
    /// <param name="differences">The value and percentage of every differing line.</param>
    /// <returns>0 within tolerance (or without differences), 1 for the warehouse manager, 2 for the manager and the finance approver.</returns>
    public static int ApprovalLevel(InventoryCountPolicy policy, IReadOnlyCollection<(decimal Value, decimal? Percentage)> differences)
    {
        ArgumentNullException.ThrowIfNull(policy);
        ArgumentNullException.ThrowIfNull(differences);
        if (differences.Count == 0)
        {
            return 0;
        }

        var gross = Math.Round(differences.Sum(d => Math.Abs(d.Value)), 2, MidpointRounding.AwayFromZero);
        var undefined = differences.Any(d => d.Percentage is null);
        var worst = differences.Where(d => d.Percentage is not null).Select(d => d.Percentage!.Value).DefaultIfEmpty(0m).Max();
        decimal? percentage = undefined ? null : worst;
        var second = Exceeds(policy.Level2ThresholdPercent, policy.Level2ThresholdValue, percentage, gross, undefined);
        var first = Exceeds(policy.Level1ThresholdPercent, policy.Level1ThresholdValue, percentage, gross, undefined);
        return (second, first) switch
        {
            (true, _) => 2,
            (_, true) => 1,
            _ => 0,
        };
    }

    private static bool Exceeds(decimal? thresholdPercent, decimal? thresholdValue, decimal? percentage, decimal value, bool undefinedPercentage)
    {
        var percentageExceeded = thresholdPercent is { } limit && (undefinedPercentage || (percentage is { } actual && actual > limit));
        return percentageExceeded || (thresholdValue is { } cap && Math.Abs(value) > cap);
    }
}
