// <copyright file="UpdateCountPolicyCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Inventory.CountPolicy;

/// <summary>
/// Changes the supplied settings of the counting policy of the tenant (a manager decision: owner or admin); the policy is created on
/// the first save.
/// </summary>
public sealed record UpdateCountPolicyCommand : ICommand<CountPolicyDto>, ITransactionalRequest
{
    /// <summary>
    /// Gets the share of class A (more than 0, less than 100).
    /// </summary>
    public Optional<decimal?> AbcAShare { get; init; }

    /// <summary>
    /// Gets the share of classes A and B (more than 0, at most 100).
    /// </summary>
    public Optional<decimal?> AbcBShare { get; init; }

    /// <summary>
    /// Gets the length of the ABC consumption period in days (1 to 3660).
    /// </summary>
    public Optional<int?> AbcPeriodDays { get; init; }

    /// <summary>
    /// Gets the count interval of class A in days (1 to 3660).
    /// </summary>
    public Optional<int?> IntervalDaysA { get; init; }

    /// <summary>
    /// Gets the count interval of class B in days (1 to 3660).
    /// </summary>
    public Optional<int?> IntervalDaysB { get; init; }

    /// <summary>
    /// Gets the count interval of class C in days (1 to 3660).
    /// </summary>
    public Optional<int?> IntervalDaysC { get; init; }

    /// <summary>
    /// Gets the class given to a new item: "A", "B" or "C".
    /// </summary>
    public Optional<string?> NewItemClass { get; init; }

    /// <summary>
    /// Gets a value indicating whether sessions are blind unless they say otherwise.
    /// </summary>
    public Optional<bool?> BlindByDefault { get; init; }

    /// <summary>
    /// Gets a value indicating whether a recount shows the first count.
    /// </summary>
    public Optional<bool?> RevealFirstCountOnRecount { get; init; }

    /// <summary>
    /// Gets the variance percentage that sends a line back for a recount (0 to 100000), or null for none.
    /// </summary>
    public Optional<decimal?> RecountThresholdPercent { get; init; }

    /// <summary>
    /// Gets the variance value that sends a line back for a recount (0 or more), or null for none.
    /// </summary>
    public Optional<decimal?> RecountThresholdValue { get; init; }

    /// <summary>
    /// Gets the maximum number of recount rounds (0 to 10).
    /// </summary>
    public Optional<int?> MaxRecountRounds { get; init; }

    /// <summary>
    /// Gets the approval mode: "workflow" or "multi_level".
    /// </summary>
    public Optional<string?> ApprovalMode { get; init; }

    /// <summary>
    /// Gets a value indicating whether the differences within the tolerance are posted at once.
    /// </summary>
    public Optional<bool?> AutoApproveWithinTolerance { get; init; }

    /// <summary>
    /// Gets the percentage of the first approval level (0 to 100000), or null for none.
    /// </summary>
    public Optional<decimal?> Level1ThresholdPercent { get; init; }

    /// <summary>
    /// Gets the value of the first approval level (0 or more), or null for none.
    /// </summary>
    public Optional<decimal?> Level1ThresholdValue { get; init; }

    /// <summary>
    /// Gets the percentage of the second approval level (0 to 100000), or null for none.
    /// </summary>
    public Optional<decimal?> Level2ThresholdPercent { get; init; }

    /// <summary>
    /// Gets the value of the second approval level (0 or more), or null for none.
    /// </summary>
    public Optional<decimal?> Level2ThresholdValue { get; init; }

    /// <summary>
    /// Gets a value indicating whether the approver must differ from the counters.
    /// </summary>
    public Optional<bool?> EnforceSegregationOfDuties { get; init; }

    /// <summary>
    /// Gets the inventory ledger account (at most 20 characters).
    /// </summary>
    public Optional<string?> InventoryAccountCode { get; init; }

    /// <summary>
    /// Gets the ledger account of the count gains (at most 20 characters).
    /// </summary>
    public Optional<string?> GainAccountCode { get; init; }

    /// <summary>
    /// Gets the ledger account of the count losses (at most 20 characters).
    /// </summary>
    public Optional<string?> LossAccountCode { get; init; }
}
