// <copyright file="PickingWaveHeldOrder.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Wms.PickingWaves.Planning;

namespace FatturaFacile.Application.Wms.PickingWaves;

/// <summary>A sales order whose stock is held for a new wave.</summary>
/// <param name="Plan">What it takes from the shelves.</param>
/// <param name="WeightKg">The weight of its open lines.</param>
public sealed record PickingWaveHeldOrder(PickPlanOrder Plan, decimal WeightKg)
{
    /// <summary>Gets the units held.</summary>
    public decimal Units => Plan.Supply.Sum(r => r.Quantity);
}
