// <copyright file="PalletParcelPlacement.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Wms;

/// <summary>
/// The place of a parcel on a pallet.
/// </summary>
/// <param name="ShipmentParcelId">The parcel.</param>
/// <param name="SalesOrderId">The sales order.</param>
/// <param name="LayerNumber">The layer, from the bottom.</param>
/// <param name="Position">The position within the layer.</param>
/// <param name="WeightKg">The weight.</param>
/// <param name="VolumeM3">The volume.</param>
/// <param name="IsStackable">Whether something may stand on it.</param>
public sealed record PalletParcelPlacement(Guid ShipmentParcelId, Guid SalesOrderId, int LayerNumber, int Position, decimal WeightKg, decimal VolumeM3, bool IsStackable);
