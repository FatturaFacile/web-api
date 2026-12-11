// <copyright file="GetStockPickListQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Inventory.Picking;

/// <summary>
/// Gets a pick list with its stops in walking order.
/// </summary>
/// <param name="Id">The pick list.</param>
public sealed record GetStockPickListQuery(Guid Id) : IQuery<StockPickListDto>;
