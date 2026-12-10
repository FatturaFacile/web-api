// <copyright file="GetAvailabilityQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Inventory.Availability;

/// <summary>
/// Gets the stock of an item that can be allocated in a warehouse.
/// </summary>
/// <param name="StockItemId">The stock item (required).</param>
/// <param name="WarehouseId">The warehouse (required).</param>
public sealed record GetAvailabilityQuery(Guid? StockItemId, Guid? WarehouseId) : IQuery<AvailabilityDto>;
