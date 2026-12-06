// <copyright file="IDocumentUsageCounter.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Settings.DocumentQuota;

/// <summary>
/// Counts the documents the active tenant issued in a year, the input of the document quota. The invoicing and sales
/// features provide the real implementation.
/// </summary>
public interface IDocumentUsageCounter
{
    /// <summary>
    /// Counts the sales invoices dated in the year, proforma invoices and deleted ones excluded.
    /// </summary>
    /// <param name="year">The calendar year.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The number of invoices.</returns>
    public Task<int> CountInvoicesAsync(int year, CancellationToken cancellationToken);

    /// <summary>
    /// Counts the commercial documents of type "sale" of the fiscal year.
    /// </summary>
    /// <param name="year">The fiscal year.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The number of commercial documents.</returns>
    public Task<int> CountCommercialDocumentsAsync(int year, CancellationToken cancellationToken);
}
