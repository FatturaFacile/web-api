// <copyright file="EvmListing.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.ProjectManagement;

namespace FatturaFacile.Application.ProjectManagement.Evm;

/// <summary>The grid columns of earned value snapshots.</summary>
public static class EvmListing
{
    /// <summary>Gets the columns of snapshots.</summary>
    public static GridColumnMap<PrjEvmSnapshot> Snapshots { get; } = new GridColumnMap<PrjEvmSnapshot>()
        .Add("id", x => x.Id)
        .Add("snapshot_date", x => x.SnapshotDate)
        .Add("earned_value", x => x.EarnedValue)
        .Add("actual_cost", x => x.ActualCost)
        .Add("health_status", x => x.HealthStatus);
}
