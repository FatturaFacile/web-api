// <copyright file="ApproveInvoiceCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Sales.Invoices;

/// <summary>
/// Approves a draft invoice: it waits to be issued (Laravel "InvoicingService::approveInvoice").
/// </summary>
/// <param name="Id">The invoice identifier.</param>
public sealed record ApproveInvoiceCommand(Guid Id) : ICommand<InvoiceDto>, ITransactionalRequest;
