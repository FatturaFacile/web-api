// <copyright file="PalletLoad.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Wms;

/// <summary>
/// The totals of a consolidated pallet.
/// </summary>
/// <param name="ParcelsCount">The number of parcels.</param>
/// <param name="OrdersCount">The number of orders.</param>
/// <param name="ParcelsWeightKg">The weight of the parcels.</param>
/// <param name="GrossWeightKg">The weight with the pallet tare.</param>
/// <param name="VolumeM3">The volume of the parcels.</param>
/// <param name="StackHeightCm">The height of the stack.</param>
public sealed record PalletLoad(int ParcelsCount, int OrdersCount, decimal ParcelsWeightKg, decimal GrossWeightKg, decimal VolumeM3, decimal StackHeightCm);
