// <copyright file="ConfirmPurchaseOrderCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Purchases.Orders;

/// <summary>
/// Confirms a purchase order ("POST /api/v1/purchases/orders/{id}/confirm"): a draft or approved order is sent to the
/// supplier.
/// </summary>
/// <param name="Id">The order identifier.</param>
public sealed record ConfirmPurchaseOrderCommand(Guid Id) : ICommand<PurchaseOrderDto>, ITransactionalRequest;
