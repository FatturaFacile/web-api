// <copyright file="GetInventoryAdjustmentQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Inventory.Adjustments;

/// <summary>
/// Gets a stock adjustment with its warehouse.
/// </summary>
/// <param name="Id">The adjustment.</param>
public sealed record GetInventoryAdjustmentQuery(Guid Id) : IQuery<InventoryAdjustmentDto>;
