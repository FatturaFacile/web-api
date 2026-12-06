// <copyright file="ListInvoiceMatchHistoryQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Procurement.InvoiceMatching;

/// <summary>
/// Lists every matching run of an invoice, newest first (Laravel "InvoiceMatchingController::history").
/// </summary>
/// <param name="InvoiceId">The supplier invoice.</param>
public sealed record ListInvoiceMatchHistoryQuery(Guid InvoiceId) : IQuery<IReadOnlyList<InvoiceMatchRunDto>>;
