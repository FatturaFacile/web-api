// <copyright file="ListPurchaseOrdersQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Purchases.Orders;

/// <summary>
/// Lists the purchase orders with their suppliers and lines ("GET /api/v1/purchases/orders"): newest document date first
/// unless the grid sorts differently.
/// </summary>
/// <param name="Grid">The grid parameters.</param>
public sealed record ListPurchaseOrdersQuery(GridRequest Grid) : IQuery<GridResult<PurchaseOrderDto>>;
