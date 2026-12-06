// <copyright file="NoSupplierInvoiceMatchSource.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Procurement.Common;

namespace FatturaFacile.Application.Procurement.Performance;

/// <summary>
/// The default <see cref="ISupplierInvoiceMatchSource"/>: no invoice is matched yet, so there is no invoice accuracy.
/// </summary>
public sealed class NoSupplierInvoiceMatchSource : ISupplierInvoiceMatchSource
{
    /// <inheritdoc />
    public Task<InvoiceMatchSummary> SummarizeAsync(Guid supplierId, ProcurementPeriod period, CancellationToken cancellationToken) =>
        Task.FromResult(InvoiceMatchSummary.None);
}
