// <copyright file="PickPlan.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Wms.PickingWaves.Planning;

/// <summary>The routed tasks of a wave.</summary>
/// <param name="Tasks">The tasks.</param>
/// <param name="DistanceMeters">The routed walk.</param>
/// <param name="BaselineMeters">The walk of picking order by order.</param>
/// <param name="SavedPercent">The share of the walk saved.</param>
public sealed record PickPlan(IReadOnlyList<PickPlanTask> Tasks, decimal DistanceMeters, decimal BaselineMeters, decimal SavedPercent)
{
    /// <summary>Gets the number of stops.</summary>
    public int TotalLines => Tasks.Sum(t => t.Lines.Count);
}
