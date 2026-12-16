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

    /// <summary>Gets the currencies the screens offer.</summary>
    public IReadOnlyList<string> Currencies { get; init; } = [];

    /// <summary>Gets the spot shocks of the sensitivity simulation, in percent.</summary>
    public IReadOnlyList<decimal> SensitivityPresets { get; init; } = [];

    /// <summary>Gets the hedge ratio policy.</summary>
    public HedgePolicyDto HedgePolicy { get; init; } = new();

    /// <summary>Gets the dollar-offset corridor.</summary>
    public EffectivenessCorridorDto EffectivenessCorridor { get; init; } = new();
}
