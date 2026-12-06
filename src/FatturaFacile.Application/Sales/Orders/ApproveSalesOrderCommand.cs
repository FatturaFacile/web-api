// <copyright file="ApproveSalesOrderCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Sales.Orders;

/// <summary>
/// Approves a sales order internally ("POST /api/v1/invoicing/orders/{id}/approve", Laravel "SalesOrderService::approveOrder");
/// reserved to the owner, admin and sales manager roles.
/// </summary>
/// <param name="Id">The order to approve.</param>
public sealed record ApproveSalesOrderCommand(Guid Id) : ICommand<SalesOrderDto>, ITransactionalRequest;
