// <copyright file="UnplacedParcelDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Wms.Pallets;

/// <summary>
/// A parcel that fits no pallet.
/// </summary>
/// <param name="ShipmentParcelId">The parcel.</param>
/// <param name="SalesOrderId">The sales order.</param>
/// <param name="Reason">"dimensions", "footprint", "height" or "weight".</param>
public sealed record UnplacedParcelDto(Guid ShipmentParcelId, Guid SalesOrderId, string Reason);
