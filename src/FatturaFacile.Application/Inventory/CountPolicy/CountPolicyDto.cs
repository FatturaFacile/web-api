// <copyright file="CountPolicyDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Domain.Inventory;

namespace FatturaFacile.Application.Inventory.CountPolicy;

/// <summary>
/// The counting policy of the tenant (the legacy "InventoryCountPolicyResource"): the stored one, or the defaults when none was saved
/// yet.
/// </summary>
/// <param name="IsDefault">Whether the tenant has not saved a policy yet.</param>
/// <param name="AbcAShare">The share of class A (percent), two decimals.</param>
/// <param name="AbcBShare">The share of classes A and B (percent), two decimals.</param>
/// <param name="AbcPeriodDays">The length of the ABC consumption period in days.</param>
/// <param name="IntervalDaysA">The count interval of class A in days.</param>
/// <param name="IntervalDaysB">The count interval of class B in days.</param>
/// <param name="IntervalDaysC">The count interval of class C in days.</param>
/// <param name="NewItemClass">The class given to a new item.</param>
/// <param name="BlindByDefault">Whether sessions are blind unless they say otherwise.</param>
/// <param name="RevealFirstCountOnRecount">Whether a recount shows the first count.</param>
/// <param name="RecountThresholdPercent">The variance percentage that sends a line back for a recount, two decimals.</param>
/// <param name="RecountThresholdValue">The variance value that sends a line back for a recount, two decimals.</param>
/// <param name="MaxRecountRounds">The maximum number of recount rounds.</param>
/// <param name="ApprovalMode">The approval mode: "workflow" or "multi_level".</param>
/// <param name="AutoApproveWithinTolerance">Whether the differences within the tolerance are posted at once.</param>
/// <param name="Level1ThresholdPercent">The percentage of the first approval level, two decimals.</param>
/// <param name="Level1ThresholdValue">The value of the first approval level, two decimals.</param>
/// <param name="Level2ThresholdPercent">The percentage of the second approval level, two decimals.</param>
/// <param name="Level2ThresholdValue">The value of the second approval level, two decimals.</param>
/// <param name="EnforceSegregationOfDuties">Whether the approver must differ from the counters.</param>
/// <param name="InventoryAccountCode">The inventory ledger account.</param>
/// <param name="GainAccountCode">The ledger account of the count gains.</param>
/// <param name="LossAccountCode">The ledger account of the count losses.</param>
/// <param name="CadenceA">The label of the interval of class A.</param>
/// <param name="CadenceB">The label of the interval of class B.</param>
/// <param name="CadenceC">The label of the interval of class C.</param>
public sealed record CountPolicyDto(
    bool IsDefault,
    string AbcAShare,
    string AbcBShare,
    int AbcPeriodDays,
    int IntervalDaysA,
    int IntervalDaysB,
    int IntervalDaysC,
    string NewItemClass,
    bool BlindByDefault,
    bool RevealFirstCountOnRecount,
    string? RecountThresholdPercent,
    string? RecountThresholdValue,
    int MaxRecountRounds,
    string ApprovalMode,
    bool AutoApproveWithinTolerance,
    string? Level1ThresholdPercent,
    string? Level1ThresholdValue,
    string? Level2ThresholdPercent,
    string? Level2ThresholdValue,
    bool EnforceSegregationOfDuties,
    string InventoryAccountCode,
    string GainAccountCode,
    string LossAccountCode,
    string CadenceA,
    string CadenceB,
    string CadenceC)
{
    /// <summary>
    /// Gets the label of a count interval: "monthly", "quarterly", "semi_annual", "annual" or "custom".
    /// </summary>
    /// <param name="days">The interval in days.</param>
    /// <returns>The label.</returns>
    public static string Cadence(int days) => days switch
    {
        30 => "monthly",
        90 => "quarterly",
        180 => "semi_annual",
        365 => "annual",
        _ => "custom",
    };

    /// <summary>
    /// Maps a policy.
    /// </summary>
    /// <param name="policy">The stored policy, or <see langword="null"/> for the defaults.</param>
    /// <returns>The DTO.</returns>
    public static CountPolicyDto From(InventoryCountPolicy? policy)
    {
        var current = policy ?? new InventoryCountPolicy();
        return new CountPolicyDto(
            policy is null,
            Two(current.AbcAShare),
            Two(current.AbcBShare),
            current.AbcPeriodDays,
            current.IntervalDaysA,
            current.IntervalDaysB,
            current.IntervalDaysC,
            current.NewItemClass,
            current.BlindByDefault,
            current.RevealFirstCountOnRecount,
            Two(current.RecountThresholdPercent),
            Two(current.RecountThresholdValue),
            current.MaxRecountRounds,
            current.ApprovalMode,
            current.AutoApproveWithinTolerance,
            Two(current.Level1ThresholdPercent),
            Two(current.Level1ThresholdValue),
            Two(current.Level2ThresholdPercent),
            Two(current.Level2ThresholdValue),
            current.EnforceSegregationOfDuties,
            current.InventoryAccountCode,
            current.GainAccountCode,
            current.LossAccountCode,
            Cadence(current.IntervalDaysA),
            Cadence(current.IntervalDaysB),
            Cadence(current.IntervalDaysC));
    }

    private static string Two(decimal value) => value.ToString("0.00", CultureInfo.InvariantCulture);

    private static string? Two(decimal? value) => value is { } number ? Two(number) : null;
}
