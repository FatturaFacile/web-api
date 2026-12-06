// <copyright file="InvoiceSalesOrderCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Sales.Invoices;

/// <summary>
/// Invoices what is left to invoice on a sales order ("POST /api/v1/sales/orders/{id}/invoice").
/// </summary>
/// <param name="OrderId">The order identifier.</param>
public sealed record InvoiceSalesOrderCommand(Guid OrderId) : ICommand<InvoiceDto>, ITransactionalRequest;
