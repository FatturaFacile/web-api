// <copyright file="ISupplierInvoiceMatchSource.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Procurement.Common;

namespace FatturaFacile.Application.Procurement.Performance;

/// <summary>
/// Summarizes the invoice matching runs of a supplier for the invoice accuracy of its rating (Laravel reads
/// "invoice_matching_runs"). The default source finds none until the invoice matching slice is ported.
/// </summary>
public interface ISupplierInvoiceMatchSource
{
    /// <summary>
    /// Summarizes the current matching runs of a supplier created in a period.
    /// </summary>
    /// <param name="supplierId">The supplier.</param>
    /// <param name="period">The period.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The number of runs and of blocked runs.</returns>
    public Task<InvoiceMatchSummary> SummarizeAsync(Guid supplierId, ProcurementPeriod period, CancellationToken cancellationToken);
}
