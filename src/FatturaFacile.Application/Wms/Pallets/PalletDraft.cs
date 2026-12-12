// <copyright file="PalletDraft.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Wms.Pallets;

/// <summary>
/// A pallet being filled by the planner.
/// </summary>
internal sealed class PalletDraft
{
    /// <summary>Gets or sets the weight of the parcels.</summary>
    public decimal WeightKg { get; set; }

    /// <summary>Gets or sets a value indicating whether no further layer may be added.</summary>
    public bool IsCapped { get; set; }

    /// <summary>Gets the layers from the bottom.</summary>
    public List<PalletLayer> Layers { get; } = [];

    /// <summary>Gets the stack height.</summary>
    public decimal HeightCm => Layers.Sum(l => l.HeightCm);
}
