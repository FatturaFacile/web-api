// <copyright file="PostInvoiceCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Sales.Invoices;

/// <summary>
/// Issues a draft or approved invoice (Laravel "InvoicingService::postInvoice"); posting an issued invoice again returns it.
/// </summary>
/// <param name="Id">The invoice identifier.</param>
public sealed record PostInvoiceCommand(Guid Id) : ICommand<InvoiceDto>, ITransactionalRequest;
