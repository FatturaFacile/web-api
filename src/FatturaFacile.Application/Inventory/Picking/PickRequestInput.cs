// <copyright file="PickRequestInput.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Inventory.Picking;

/// <summary>
/// One request of a new pick list: a quantity of an item, optionally of one lot or following a reservation.
/// </summary>
/// <param name="StockItemId">The stock item.</param>
/// <param name="Quantity">The quantity to pick.</param>
/// <param name="LotId">The lot to take it from, if restricted.</param>
/// <param name="ReservationId">The reservation to follow (the reservations are not ported, so a value is always refused).</param>
public sealed record PickRequestInput(Optional<Guid?> StockItemId, Optional<decimal?> Quantity, Optional<Guid?> LotId, Optional<Guid?> ReservationId);
