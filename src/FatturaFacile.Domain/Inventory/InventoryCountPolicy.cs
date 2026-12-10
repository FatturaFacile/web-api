// <copyright file="InventoryCountPolicy.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Inventory;

/// <summary>
/// The counting policy of a tenant (table "inventory_count_policies"): the ABC settings, the count cadence of every class, the blind
/// and recount rules, the approval rules of the count differences and the ledger accounts they post to. A tenant without a row uses
/// the defaults.
/// </summary>
public sealed class InventoryCountPolicy : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>
    /// The default share of class A (percent).
    /// </summary>
    public const decimal DefaultAShare = 80m;

    /// <summary>
    /// The default share of classes A and B (percent).
    /// </summary>
    public const decimal DefaultBShare = 95m;

    /// <summary>
    /// The default length of the ABC consumption period in days.
    /// </summary>
    public const int DefaultPeriodDays = 365;

    /// <summary>
    /// The default class of a new item.
    /// </summary>
    public const string DefaultNewItemClass = "C";

    /// <summary>
    /// The approval mode in which the workflow of the tenant decides the count differences.
    /// </summary>
    public const string ModeWorkflow = "workflow";

    /// <summary>
    /// The approval mode with the warehouse manager and finance levels.
    /// </summary>
    public const string ModeMultiLevel = "multi_level";

    /// <summary>
    /// The default count interval of class A in days.
    /// </summary>
    public const int DefaultIntervalA = 30;

    /// <summary>
    /// The default count interval of class B in days.
    /// </summary>
    public const int DefaultIntervalB = 90;

    /// <summary>
    /// The default count interval of class C in days.
    /// </summary>
    public const int DefaultIntervalC = 180;

    /// <summary>
    /// The default maximum number of recount rounds.
    /// </summary>
    public const int DefaultMaxRecountRounds = 2;

    /// <summary>
    /// The default inventory ledger account code.
    /// </summary>
    public const string DefaultInventoryAccount = "1200";

    /// <summary>
    /// The default count gain ledger account code.
    /// </summary>
    public const string DefaultGainAccount = "4910";

    /// <summary>
    /// The default count loss ledger account code.
    /// </summary>
    public const string DefaultLossAccount = "5100";

    /// <summary>
    /// The maximum length of a ledger account code.
    /// </summary>
    public const int AccountCodeMaxLength = 20;

    /// <summary>
    /// The approval modes.
    /// </summary>
    public static readonly IReadOnlyList<string> ApprovalModes = [ModeWorkflow, ModeMultiLevel];

    /// <summary>
    /// Gets the owning tenant.
    /// </summary>
    public Guid? TenantId { get; private set; }

    /// <summary>
    /// Gets the share of class A (percent).
    /// </summary>
    public decimal AbcAShare { get; private set; } = DefaultAShare;

    /// <summary>
    /// Gets the share of classes A and B (percent).
    /// </summary>
    public decimal AbcBShare { get; private set; } = DefaultBShare;

    /// <summary>
    /// Gets the length of the ABC consumption period in days.
    /// </summary>
    public int AbcPeriodDays { get; private set; } = DefaultPeriodDays;

    /// <summary>
    /// Gets the class given to a new item.
    /// </summary>
    public string NewItemClass { get; private set; } = DefaultNewItemClass;

    /// <summary>
    /// Gets the count interval of class A in days.
    /// </summary>
    public int IntervalDaysA { get; private set; } = DefaultIntervalA;

    /// <summary>
    /// Gets the count interval of class B in days.
    /// </summary>
    public int IntervalDaysB { get; private set; } = DefaultIntervalB;

    /// <summary>
    /// Gets the count interval of class C in days.
    /// </summary>
    public int IntervalDaysC { get; private set; } = DefaultIntervalC;

    /// <summary>
    /// Gets a value indicating whether a count session is blind (the sheet hides the system quantity) unless it says otherwise.
    /// </summary>
    public bool BlindByDefault { get; private set; } = true;

    /// <summary>
    /// Gets a value indicating whether the first count of a recounted line is shown to the counter.
    /// </summary>
    public bool RevealFirstCountOnRecount { get; private set; }

    /// <summary>
    /// Gets the variance (percent) above which a line is sent back for a recount, if any.
    /// </summary>
    public decimal? RecountThresholdPercent { get; private set; }

    /// <summary>
    /// Gets the variance value above which a line is sent back for a recount, if any.
    /// </summary>
    public decimal? RecountThresholdValue { get; private set; }

    /// <summary>
    /// Gets the maximum number of recount rounds of a line.
    /// </summary>
    public int MaxRecountRounds { get; private set; } = DefaultMaxRecountRounds;

    /// <summary>
    /// Gets the approval mode: "workflow" or "multi_level".
    /// </summary>
    public string ApprovalMode { get; private set; } = ModeWorkflow;

    /// <summary>
    /// Gets a value indicating whether the differences within the tolerance are posted without approval.
    /// </summary>
    public bool AutoApproveWithinTolerance { get; private set; } = true;

    /// <summary>
    /// Gets the variance (percent) above which the first approval level is needed, if any.
    /// </summary>
    public decimal? Level1ThresholdPercent { get; private set; }

    /// <summary>
    /// Gets the variance value above which the first approval level is needed, if any.
    /// </summary>
    public decimal? Level1ThresholdValue { get; private set; }

    /// <summary>
    /// Gets the variance (percent) above which the second approval level is needed, if any.
    /// </summary>
    public decimal? Level2ThresholdPercent { get; private set; }

    /// <summary>
    /// Gets the variance value above which the second approval level is needed, if any.
    /// </summary>
    public decimal? Level2ThresholdValue { get; private set; }

    /// <summary>
    /// Gets a value indicating whether the approver of a count must differ from the people who counted it.
    /// </summary>
    public bool EnforceSegregationOfDuties { get; private set; } = true;

    /// <summary>
    /// Gets the code of the inventory ledger account.
    /// </summary>
    public string InventoryAccountCode { get; private set; } = DefaultInventoryAccount;

    /// <summary>
    /// Gets the code of the ledger account of the count gains.
    /// </summary>
    public string GainAccountCode { get; private set; } = DefaultGainAccount;

    /// <summary>
    /// Gets the code of the ledger account of the count losses.
    /// </summary>
    public string LossAccountCode { get; private set; } = DefaultLossAccount;

    /// <summary>
    /// Gets a value indicating whether the approval has two levels.
    /// </summary>
    public bool IsMultiLevel => string.Equals(ApprovalMode, ModeMultiLevel, StringComparison.Ordinal);

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <summary>
    /// Sets the ABC settings.
    /// </summary>
    /// <param name="aShare">The share of class A.</param>
    /// <param name="bShare">The share of classes A and B.</param>
    /// <param name="periodDays">The length of the consumption period.</param>
    /// <param name="newItemClass">The class of a new item.</param>
    public void SetAbc(decimal aShare, decimal bShare, int periodDays, string newItemClass)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(newItemClass);
        AbcAShare = aShare;
        AbcBShare = bShare;
        AbcPeriodDays = periodDays;
        NewItemClass = newItemClass;
    }

    /// <summary>
    /// Gets the count interval of an ABC class.
    /// </summary>
    /// <param name="abcClass">The class "A", "B" or "C".</param>
    /// <returns>The interval in days (class C for any other value).</returns>
    public int IntervalDaysFor(string abcClass) => abcClass switch
    {
        "A" => IntervalDaysA,
        "B" => IntervalDaysB,
        _ => IntervalDaysC,
    };

    /// <summary>
    /// Sets the count intervals.
    /// </summary>
    /// <param name="daysA">The interval of class A.</param>
    /// <param name="daysB">The interval of class B.</param>
    /// <param name="daysC">The interval of class C.</param>
    public void SetIntervals(int daysA, int daysB, int daysC)
    {
        IntervalDaysA = daysA;
        IntervalDaysB = daysB;
        IntervalDaysC = daysC;
    }

    /// <summary>
    /// Sets the blind and recount rules.
    /// </summary>
    /// <param name="blindByDefault">Whether sessions are blind unless they say otherwise.</param>
    /// <param name="revealFirstCountOnRecount">Whether a recount shows the first count.</param>
    /// <param name="thresholdPercent">The variance percentage that sends a line back, if any.</param>
    /// <param name="thresholdValue">The variance value that sends a line back, if any.</param>
    /// <param name="maxRounds">The maximum number of recount rounds.</param>
    public void SetRecount(bool blindByDefault, bool revealFirstCountOnRecount, decimal? thresholdPercent, decimal? thresholdValue, int maxRounds)
    {
        BlindByDefault = blindByDefault;
        RevealFirstCountOnRecount = revealFirstCountOnRecount;
        RecountThresholdPercent = thresholdPercent;
        RecountThresholdValue = thresholdValue;
        MaxRecountRounds = maxRounds;
    }

    /// <summary>
    /// Sets the approval rules.
    /// </summary>
    /// <param name="mode">The approval mode.</param>
    /// <param name="autoApproveWithinTolerance">Whether the differences within the tolerance are posted at once.</param>
    /// <param name="level1Percent">The percentage of the first level, if any.</param>
    /// <param name="level1Value">The value of the first level, if any.</param>
    /// <param name="level2Percent">The percentage of the second level, if any.</param>
    /// <param name="level2Value">The value of the second level, if any.</param>
    /// <param name="segregationOfDuties">Whether the approver must differ from the counters.</param>
    public void SetApproval(string mode, bool autoApproveWithinTolerance, decimal? level1Percent, decimal? level1Value, decimal? level2Percent, decimal? level2Value, bool segregationOfDuties)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(mode);
        ApprovalMode = mode;
        AutoApproveWithinTolerance = autoApproveWithinTolerance;
        Level1ThresholdPercent = level1Percent;
        Level1ThresholdValue = level1Value;
        Level2ThresholdPercent = level2Percent;
        Level2ThresholdValue = level2Value;
        EnforceSegregationOfDuties = segregationOfDuties;
    }

    /// <summary>
    /// Sets the ledger accounts.
    /// </summary>
    /// <param name="inventory">The inventory account code.</param>
    /// <param name="gain">The gain account code.</param>
    /// <param name="loss">The loss account code.</param>
    public void SetAccounts(string inventory, string gain, string loss)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(inventory);
        ArgumentException.ThrowIfNullOrWhiteSpace(gain);
        ArgumentException.ThrowIfNullOrWhiteSpace(loss);
        InventoryAccountCode = inventory;
        GainAccountCode = gain;
        LossAccountCode = loss;
    }
}
