// <copyright file="SrmComplianceReader.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Procurement.Common;
using FatturaFacile.Domain.Procurement;
using FatturaFacile.Domain.Purchases;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Procurement.Srm;

/// <summary>
/// Reads the compliance figures of the SRM dashboard: the invoices that the matching blocked and the qualification of the
/// suppliers (Laravel "SrmDashboardService").
/// </summary>
/// <param name="runs">The matching runs.</param>
/// <param name="invoices">The supplier invoices.</param>
/// <param name="suppliers">The suppliers.</param>
/// <param name="documents">The supplier documents.</param>
public sealed class SrmComplianceReader(
    IRepository<InvoiceMatchingRun> runs,
    IRepository<PassiveInvoice> invoices,
    IRepository<Supplier> suppliers,
    IRepository<SupplierDocument> documents)
{
    private const int ListSize = 5;
    private const int ExpiringDays = 30;

    /// <summary>
    /// Counts the invoices that the current matching run blocks and lists the five most recent.
    /// </summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The figures.</returns>
    public Task<SrmBlockedInvoicesDto> BlockedInvoicesAsync(CancellationToken cancellationToken) => BlockedInvoicesCoreAsync(cancellationToken);

    /// <summary>
    /// Counts the suppliers per qualification status and the expiring and expired qualification documents.
    /// </summary>
    /// <param name="today">Today, in the time zone of the tenant.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The figures.</returns>
    public Task<SrmSuppliersDto> SuppliersAsync(DateOnly today, CancellationToken cancellationToken) => SuppliersCoreAsync(today, cancellationToken);

    private async Task<SrmBlockedInvoicesDto> BlockedInvoicesCoreAsync(CancellationToken cancellationToken)
    {
        var blocking = InvoiceMatchStatuses.Blocking;
        var rows = (await runs.ListAsync(r => r.IsCurrent && blocking.Contains(r.Status), cancellationToken).ConfigureAwait(false))
            .OrderByDescending(r => r.BlockedAt)
            .ThenBy(r => r.Id)
            .ToList();
        var top = rows.Take(ListSize).ToList();
        var supplierIds = top.Select(r => r.SupplierId).OfType<Guid>().Distinct().ToList();
        var invoiceIds = top.Select(r => r.PassiveInvoiceId).Distinct().ToList();
        var names = supplierIds.Count == 0
            ? []
            : (await suppliers.ListAsync(s => supplierIds.Contains(s.Id), cancellationToken).ConfigureAwait(false)).ToDictionary(s => s.Id, s => s.CompanyName);
        var numbers = invoiceIds.Count == 0
            ? []
            : (await invoices.ListAsync(i => invoiceIds.Contains(i.Id), cancellationToken).ConfigureAwait(false)).ToDictionary(i => i.Id, i => i.InvoiceNumber);
        return new SrmBlockedInvoicesDto(
            rows.Count,
            ProcurementDecimal.Text(rows.Sum(r => Math.Abs(r.VarianceAmount))),
            [
                .. top.Select(r => new SrmBlockedInvoiceDto(
                    r.Id,
                    r.PassiveInvoiceId,
                    r.PurchaseOrderId,
                    numbers.GetValueOrDefault(r.PassiveInvoiceId),
                    r.SupplierId is { } supplierId ? names.GetValueOrDefault(supplierId) : null,
                    r.Status,
                    r.Currency,
                    ProcurementDecimal.Text(r.VarianceAmount),
                    r.BlockedAt)),
            ]);
    }

    private async Task<SrmSuppliersDto> SuppliersCoreAsync(DateOnly today, CancellationToken cancellationToken)
    {
        var horizon = today.AddDays(ExpiringDays);
        var all = await suppliers.ListAsync(predicate: null, cancellationToken).ConfigureAwait(false);
        var dated = await documents.ListAsync(d => d.ExpiresAt != null, cancellationToken).ConfigureAwait(false);
        return new SrmSuppliersDto(
            all.GroupBy(s => s.QualificationStatus, StringComparer.Ordinal).OrderBy(g => g.Key, StringComparer.Ordinal).ToDictionary(g => g.Key, g => g.Count(), StringComparer.Ordinal),
            dated.Count(d => d.ExpiresAt >= today && d.ExpiresAt <= horizon),
            dated.Count(d => d.ExpiresAt < today));
    }
}
