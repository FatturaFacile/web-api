// <copyright file="GroupEngineInput.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.GroupConsolidation;

namespace FatturaFacile.Application.GroupConsolidation;

/// <summary>Everything a consolidation run reads.</summary>
public sealed record GroupEngineInput
{
    /// <summary>Gets the entities, in code order.</summary>
    public required IReadOnlyList<GroupNodeInfo> Nodes { get; init; }

    /// <summary>Gets the reporting packages.</summary>
    public required IReadOnlyDictionary<Guid, IReadOnlyList<GroupTrialLine>> Packages { get; init; }

    /// <summary>Gets the rates of the entities.</summary>
    public required IReadOnlyDictionary<Guid, GroupRates> Rates { get; init; }

    /// <summary>Gets the presentation currency.</summary>
    public required string PresentationCurrency { get; init; }

    /// <summary>Gets the exchange tolerance.</summary>
    public required decimal FxTolerance { get; init; }

    /// <summary>Gets the in transit tolerance.</summary>
    public required decimal InTransitTolerance { get; init; }

    /// <summary>Gets the lots with unrealized profit.</summary>
    public IReadOnlyList<InventoryProfitLot> Lots { get; init; } = [];

    /// <summary>Gets the fiscal year.</summary>
    public required int FiscalYear { get; init; }

    /// <summary>Gets the recorded write-downs.</summary>
    public IReadOnlyDictionary<(Guid NodeId, int Year), decimal> Impairments { get; init; } = new Dictionary<(Guid, int), decimal>();
}
