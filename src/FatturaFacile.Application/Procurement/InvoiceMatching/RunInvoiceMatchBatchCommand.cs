// <copyright file="RunInvoiceMatchBatchCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Procurement.InvoiceMatching;

/// <summary>
/// Matches the invoices that have no current run (Laravel "InvoiceMatchingController::batch"); every invoice is saved on its own.
/// </summary>
/// <param name="SupplierId">Restricts the batch to a supplier.</param>
/// <param name="Limit">The number of invoices (1 to 500, 100 when omitted).</param>
/// <param name="IncludeUnreferenced">Whether invoices without a purchase order are matched and blocked.</param>
public sealed record RunInvoiceMatchBatchCommand(Guid? SupplierId, int? Limit, bool? IncludeUnreferenced) : ICommand<InvoiceMatchBatchSummary>;
