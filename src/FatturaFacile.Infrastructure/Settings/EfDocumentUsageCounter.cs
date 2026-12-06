// <copyright file="EfDocumentUsageCounter.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Settings.DocumentQuota;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;
using FatturaFacile.Infrastructure.Persistence;
using FatturaFacile.Infrastructure.Persistence.QueryFilters;
using Microsoft.EntityFrameworkCore;

namespace FatturaFacile.Infrastructure.Settings;

/// <summary>
/// <see cref="IDocumentUsageCounter"/> over the active tenant. Invoices count when dated in the year, proformas excluded.
/// Commercial documents (the fiscal documents of the point of sale) count when their fiscal year is the year and their type is
/// "sale", soft-deleted rows included (Laravel "DocumentQuotaService::usedPoints" counts the raw table of the tenant).
/// </summary>
/// <param name="invoices">The invoice repository.</param>
/// <param name="context">The context, for the soft-delete-blind count of commercial documents.</param>
public sealed class EfDocumentUsageCounter(IRepository<Invoice> invoices, ApplicationDbContext context) : IDocumentUsageCounter
{
    /// <inheritdoc/>
    public Task<int> CountInvoicesAsync(int year, CancellationToken cancellationToken)
    {
        var from = new DateOnly(year, 1, 1);
        var to = new DateOnly(year, 12, 31);
        return invoices.CountAsync(i => i.Date >= from && i.Date <= to && i.InvoiceType != InvoiceTypes.Proforma, cancellationToken);
    }

    /// <inheritdoc/>
    public Task<int> CountCommercialDocumentsAsync(int year, CancellationToken cancellationToken) =>
        context.CommercialDocuments
            .IgnoreQueryFilters([QueryFilterNames.SoftDelete])
            .CountAsync(d => d.FiscalYear == year && d.DocumentType == CommercialDocument.SaleType, cancellationToken);
}
