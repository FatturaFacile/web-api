// <copyright file="PalletLayer.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Wms.Pallets;

/// <summary>
/// A layer of a pallet being filled.
/// </summary>
internal sealed class PalletLayer
{
    /// <summary>Gets or sets the covered area.</summary>
    public decimal AreaCm2 { get; set; }

    /// <summary>Gets or sets the height of the tallest parcel.</summary>
    public decimal HeightCm { get; set; }

    /// <summary>Gets the parcels.</summary>
    public List<PalletCandidate> Parcels { get; } = [];
}
