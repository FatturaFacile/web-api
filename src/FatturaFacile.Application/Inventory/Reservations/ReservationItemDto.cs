// <copyright file="ReservationItemDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Inventory.Reservations;

/// <summary>
/// The summary of the item of a reservation.
/// </summary>
/// <param name="Id">The item.</param>
/// <param name="Sku">The SKU.</param>
/// <param name="Name">The name.</param>
/// <param name="Uom">The unit of measure.</param>
/// <param name="TrackingType">The tracking type.</param>
public sealed record ReservationItemDto(Guid Id, string Sku, string Name, string Uom, string TrackingType);
