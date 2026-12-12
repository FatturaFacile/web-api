// <copyright file="PalletSpec.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Wms.Pallets;

/// <summary>
/// The pallet type and limits of a plan.
/// </summary>
/// <param name="ContainerType">The container type.</param>
/// <param name="LengthCm">The footprint length.</param>
/// <param name="WidthCm">The footprint width.</param>
/// <param name="TareKg">The pallet weight.</param>
/// <param name="MaxWeightKg">The heaviest loaded pallet.</param>
/// <param name="MaxHeightCm">The highest stack.</param>
/// <param name="LayerFillPercent">The share of a layer parcels can cover.</param>
public sealed record PalletSpec(string ContainerType, decimal LengthCm, decimal WidthCm, decimal TareKg, decimal MaxWeightKg, decimal MaxHeightCm, decimal LayerFillPercent);
