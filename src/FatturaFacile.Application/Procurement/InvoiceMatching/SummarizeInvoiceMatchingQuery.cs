// <copyright file="SummarizeInvoiceMatchingQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Procurement.InvoiceMatching;

/// <summary>
/// The figures of the matching dashboard (Laravel "InvoiceMatchingController::summary").
/// </summary>
public sealed record SummarizeInvoiceMatchingQuery : IQuery<InvoiceMatchSummaryDto>;
