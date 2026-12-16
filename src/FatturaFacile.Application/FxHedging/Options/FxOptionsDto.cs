// <copyright file="FxOptionsDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.FxHedging.Options;

/// <summary>The enumerations and defaults of the FX hedging screens (Laravel "MarketDataController::options").</summary>
public sealed record FxOptionsDto
{
    /// <summary>Gets the hedging instruments.</summary>
    public IReadOnlyList<string> InstrumentTypes { get; init; } = [];

    /// <summary>Gets the accounting designations.</summary>
    public IReadOnlyList<string> HedgePurposes { get; init; } = [];

    /// <summary>Gets the statuses of a contract.</summary>
    public IReadOnlyList<string> ContractStatuses { get; init; } = [];

    /// <summary>Gets the commercial items a contract can be allocated to.</summary>
    public IReadOnlyList<string> CommercialItemTypes { get; init; } = [];

    /// <summary>Gets the statuses of an allocation.</summary>
    public IReadOnlyList<string> AllocationStatuses { get; init; } = [];

    /// <summary>Gets the sources of a market rate.</summary>
    public IReadOnlyList<string> RateSources { get; init; } = [];

    /// <summary>Gets the events that generate an accounting entry.</summary>
    public IReadOnlyList<string> EntryEvents { get; init; } = [];

    /// <summary>Gets the statuses of an accounting entry.</summary>
    public IReadOnlyList<string> EntryStatuses { get; init; } = [];

    /// <summary>Gets the posting roles a company maps to ledger accounts.</summary>
    public IReadOnlyList<string> AccountRoles { get; init; } = [];

    /// <summary>Gets the asset classes of a securities position.</summary>
    public IReadOnlyList<string> AssetClasses { get; init; } = [];

    /// <summary>Gets the movements of the securities ledger.</summary>
    public IReadOnlyList<string> SecurityTransactionTypes { get; init; } = [];

    /// <summary>Gets the coupon frequencies of a security.</summary>
    public IReadOnlyList<string> CouponFrequencies { get; init; } = [];

    /// <summary>Gets the pooling techniques of a cash pool.</summary>
    public IReadOnlyList<string> PoolingTypes { get; init; } = [];

    /// <summary>Gets the day count conventions of the intercompany interest.</summary>
    public IReadOnlyList<string> DayCountConventions { get; init; } = [];

    /// <summary>Gets the statuses of a cash pool.</summary>
    public IReadOnlyList<string> PoolStatuses { get; init; } = [];

    /// <summary>Gets the verdicts of a safe harbour check.</summary>
    public IReadOnlyList<string> SafeHarbourStatuses { get; init; } = [];

    /// <summary>Gets the directions of a related party financing.</summary>
    public IReadOnlyList<string> SafeHarbourDirections { get; init; } = [];

    /// <summary>Gets how a safe harbour breach is handled when a pool is activated.</summary>
    public IReadOnlyList<string> SafeHarbourEnforcements { get; init; } = [];

    /// <summary>Gets the categories of a related party financing.</summary>
    public IReadOnlyList<string> FinancingCategories { get; init; } = [];

    /// <summary>Gets the currencies the screens offer.</summary>
    public IReadOnlyList<string> Currencies { get; init; } = [];

    /// <summary>Gets the spot shocks of the sensitivity simulation, in percent.</summary>
    public IReadOnlyList<decimal> SensitivityPresets { get; init; } = [];

    /// <summary>Gets the hedge ratio policy.</summary>
    public HedgePolicyDto HedgePolicy { get; init; } = new();

    /// <summary>Gets the dollar-offset corridor.</summary>
    public EffectivenessCorridorDto EffectivenessCorridor { get; init; } = new();
}
