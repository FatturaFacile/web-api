// <copyright file="InvoiceMatchBatchSummary.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Procurement.InvoiceMatching;

/// <summary>
/// The counts of a batch run (Laravel "InvoiceMatchingService::runBatch").
/// </summary>
/// <param name="Processed">The invoices matched.</param>
/// <param name="Matched">The invoices that cleared.</param>
/// <param name="Blocked">The invoices that were blocked.</param>
/// <param name="Skipped">The invoices skipped because no purchase order could be found.</param>
/// <param name="RunIds">The runs created.</param>
public sealed record InvoiceMatchBatchSummary(int Processed, int Matched, int Blocked, int Skipped, IReadOnlyList<Guid> RunIds);
