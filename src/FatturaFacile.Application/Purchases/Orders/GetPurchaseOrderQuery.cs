// <copyright file="GetPurchaseOrderQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Purchases.Orders;

/// <summary>
/// Gets a purchase order with its supplier summary and its lines ("GET /api/v1/purchases/orders/{id}").
/// </summary>
/// <param name="Id">The order identifier.</param>
public sealed record GetPurchaseOrderQuery(Guid Id) : IQuery<PurchaseOrderDto>;
