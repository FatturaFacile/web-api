// <copyright file="ShipmentFigures.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Wms;

/// <summary>
/// The counts, weights and price of a shipment.
/// </summary>
/// <param name="ParcelsCount">The number of parcel units.</param>
/// <param name="PalletsCount">The number of pallet units.</param>
/// <param name="GrossWeightKg">The gross weight.</param>
/// <param name="VolumetricWeightKg">The volumetric weight.</param>
/// <param name="ChargeableWeightKg">The chargeable weight.</param>
/// <param name="EstimatedCost">The price of the rate card, when one matches.</param>
public sealed record ShipmentFigures(int ParcelsCount, int PalletsCount, decimal GrossWeightKg, decimal VolumetricWeightKg, decimal ChargeableWeightKg, decimal? EstimatedCost);
