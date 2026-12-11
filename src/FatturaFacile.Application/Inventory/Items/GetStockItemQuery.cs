// <copyright file="GetStockItemQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Inventory.Items;

/// <summary>
/// Reads a stock item with its category and its stock in every bin.
/// </summary>
/// <param name="Id">The item.</param>
public sealed record GetStockItemQuery(Guid Id) : IQuery<StockItemDto>;
