// <copyright file="MarkSupplierInvoicePaidCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Purchases.SupplierInvoices;

/// <summary>
/// Marks a received document as paid ("POST /api/v1/purchases/supplier-invoices/{id}/mark-paid"): the open balance is settled
/// by a payment dated today, so the paid total and the status stay consistent.
/// </summary>
/// <param name="Id">The document identifier.</param>
public sealed record MarkSupplierInvoicePaidCommand(Guid Id) : ICommand<PassiveInvoiceDto>, ITransactionalRequest;
