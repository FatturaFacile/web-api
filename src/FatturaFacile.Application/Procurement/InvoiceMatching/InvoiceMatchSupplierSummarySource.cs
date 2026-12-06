// <copyright file="InvoiceMatchSupplierSummarySource.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Procurement.Common;
using FatturaFacile.Application.Procurement.Performance;
using FatturaFacile.Domain.Procurement;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Procurement.InvoiceMatching;

/// <summary>
/// Summarizes the current matching runs of a supplier created in a period for the supplier rating (the invoice accuracy: the
/// share of the runs that did not end in a blocking exception).
/// </summary>
/// <param name="runs">The matching runs.</param>
public sealed class InvoiceMatchSupplierSummarySource(IRepository<InvoiceMatchingRun> runs) : ISupplierInvoiceMatchSource
{
    /// <inheritdoc/>
    public Task<InvoiceMatchSummary> SummarizeAsync(Guid supplierId, ProcurementPeriod period, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(period);
        return SummarizeCoreAsync(supplierId, period, cancellationToken);
    }

    private async Task<InvoiceMatchSummary> SummarizeCoreAsync(Guid supplierId, ProcurementPeriod period, CancellationToken cancellationToken)
    {
        var from = period.From.ToDateTime(TimeOnly.MinValue, DateTimeKind.Utc);
        var until = period.To.AddDays(1).ToDateTime(TimeOnly.MinValue, DateTimeKind.Utc);
        var rows = await runs.ListAsync(r => r.IsCurrent && r.SupplierId == supplierId && r.CreatedAt >= from && r.CreatedAt < until, cancellationToken).ConfigureAwait(false);
        return new InvoiceMatchSummary(rows.Count, rows.Count(r => r.IsBlocking));
    }
}
