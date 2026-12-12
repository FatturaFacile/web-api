// <copyright file="PlannedPalletDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Wms;

namespace FatturaFacile.Application.Wms.Pallets;

/// <summary>
/// A pallet of a plan.
/// </summary>
/// <param name="Parcels">The parcels with their place.</param>
/// <param name="ParcelsCount">The number of parcels.</param>
/// <param name="OrdersCount">The number of orders.</param>
/// <param name="Layers">The number of layers.</param>
/// <param name="ParcelsWeightKg">The weight of the parcels.</param>
/// <param name="GrossWeightKg">The weight with the tare.</param>
/// <param name="VolumeM3">The volume of the parcels.</param>
/// <param name="StackHeightCm">The height.</param>
/// <param name="FillPercent">The used share of the envelope.</param>
/// <param name="IsCapped">Whether a parcel that carries nothing closes the pallet.</param>
public sealed record PlannedPalletDto(
    IReadOnlyList<PalletParcelPlacement> Parcels,
    int ParcelsCount,
    int OrdersCount,
    int Layers,
    decimal ParcelsWeightKg,
    decimal GrossWeightKg,
    decimal VolumeM3,
    decimal StackHeightCm,
    decimal FillPercent,
    bool IsCapped);
