// <copyright file="RmaSourceLoader.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.RmaEngine;
using FatturaFacile.Domain.Sales;

namespace FatturaFacile.Application.RmaEngine.Eligibility;

/// <summary>
/// Loads the original sales a return can refer to (Laravel "ReturnSourceRepository"): the invoices and the confirmed sales orders of
/// the active company, as <see cref="RmaSource"/> values.
/// </summary>
/// <param name="invoices">The invoices.</param>
/// <param name="invoiceItems">The invoice lines.</param>
/// <param name="salesOrders">The sales orders.</param>
/// <param name="salesOrderItems">The sales order lines.</param>
/// <param name="tenantRecords">The tenants.</param>
/// <param name="tenants">The tenant provider.</param>
/// <param name="executor">The query executor.</param>
public sealed class RmaSourceLoader(
    IRepository<Invoice> invoices,
    IRepository<InvoiceItem> invoiceItems,
    IRepository<SalesOrder> salesOrders,
    IRepository<SalesOrderItem> salesOrderItems,
    IRepository<Tenant> tenantRecords,
    ITenantProvider tenants,
    IQueryExecutor executor)
{
    /// <summary>
    /// Finds a source by kind and identifier.
    /// </summary>
    /// <param name="type">The kind of source.</param>
    /// <param name="id">The invoice or the sales order.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The source, or <see langword="null"/> when it does not exist, is not returnable or the kind is unknown.</returns>
    public Task<RmaSource?> FindAsync(string type, Guid id, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(type);
        return FindCoreAsync(type, id, cancellationToken);
    }

    /// <summary>
    /// Searches the latest sales of a customer or matching a document number, newest first.
    /// </summary>
    /// <param name="customerId">The customer, when given.</param>
    /// <param name="type">The kind of source, when given.</param>
    /// <param name="term">A part of the document number, when given.</param>
    /// <param name="limit">The most documents of each kind.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The sources.</returns>
    public Task<IReadOnlyList<RmaSource>> SearchAsync(Guid? customerId, string? type, string? term, int limit, CancellationToken cancellationToken) =>
        SearchCoreAsync(customerId, type, term, limit, cancellationToken);

    private static bool IsReturnable(Invoice invoice) => !invoice.IsCreditNote && !invoice.IsProforma;

    private async Task<RmaSource?> FindCoreAsync(string type, Guid id, CancellationToken cancellationToken)
    {
        if (string.Equals(type, RmaEngineSourceTypes.Invoice, StringComparison.Ordinal))
        {
            var invoice = await invoices.GetByIdAsync(id, cancellationToken).ConfigureAwait(false);
            return invoice is { } found && IsReturnable(found) ? (await InvoicesAsync([found], cancellationToken).ConfigureAwait(false))[0] : null;
        }

        if (string.Equals(type, RmaEngineSourceTypes.SalesOrder, StringComparison.Ordinal))
        {
            var order = await salesOrders.GetByIdAsync(id, cancellationToken).ConfigureAwait(false);
            return order is null ? null : (await OrdersAsync([order], cancellationToken).ConfigureAwait(false))[0];
        }

        return null;
    }

    private async Task<IReadOnlyList<RmaSource>> SearchCoreAsync(Guid? customerId, string? type, string? term, int limit, CancellationToken cancellationToken)
    {
        var needle = string.IsNullOrWhiteSpace(term) ? null : term.Trim().ToLowerInvariant();
        var found = new List<RmaSource>();
        if (type is null || string.Equals(type, RmaEngineSourceTypes.Invoice, StringComparison.Ordinal))
        {
            var query = invoices.Query().Where(i => i.InvoiceType != InvoiceTypes.CreditNote && i.InvoiceType != InvoiceTypes.Proforma);
            query = customerId is { } customer ? query.Where(i => i.ContactId == customer) : query;
            query = needle is null ? query : query.Where(i => i.InvoiceNumber.ToLowerInvariant().Contains(needle));
            var rows = await executor.ToListAsync(query.OrderByDescending(i => i.Date).ThenBy(i => i.Id).Take(limit), cancellationToken).ConfigureAwait(false);
            found.AddRange(await InvoicesAsync(rows, cancellationToken).ConfigureAwait(false));
        }

        if (type is null || string.Equals(type, RmaEngineSourceTypes.SalesOrder, StringComparison.Ordinal))
        {
            var query = salesOrders.Query().Where(o => o.Status != SalesOrderStatus.Draft && o.Status != SalesOrderStatus.Cancelled);
            query = customerId is { } customer ? query.Where(o => o.ContactId == customer) : query;
            query = needle is null ? query : query.Where(o => o.OrderNumber.ToLowerInvariant().Contains(needle));
            var rows = await executor.ToListAsync(query.OrderByDescending(o => o.Date).ThenBy(o => o.Id).Take(limit), cancellationToken).ConfigureAwait(false);
            found.AddRange(await OrdersAsync(rows, cancellationToken).ConfigureAwait(false));
        }

        return found;
    }

    private async Task<IReadOnlyList<RmaSource>> InvoicesAsync(IReadOnlyList<Invoice> documents, CancellationToken cancellationToken)
    {
        var ids = documents.Select(i => i.Id).ToList();
        var rows = (await invoiceItems.ListAsync(i => ids.Contains(i.InvoiceId) && i.ProductId != null, cancellationToken).ConfigureAwait(false)).ToLookup(i => i.InvoiceId);
        return
        [
            .. documents.Select(invoice => new RmaSource(
                RmaEngineSourceTypes.Invoice,
                invoice.Id,
                invoice.InvoiceNumber,
                invoice.Date,
                invoice.ContactId,
                RmaEngineCountries.FromJurisdiction(invoice.Jurisdiction),
                invoice.Currency,
                rows[invoice.Id].ToDictionary(i => i.Id, i => new RmaSourceLine(i.Id, i.ProductId!.Value, i.Description, i.Quantity, RmaRounding.Net(i.UnitPrice, i.DiscountPercentage), i.TaxRate)))),
        ];
    }

    private async Task<IReadOnlyList<RmaSource>> OrdersAsync(IReadOnlyList<SalesOrder> documents, CancellationToken cancellationToken)
    {
        var country = await TenantCountryAsync(cancellationToken).ConfigureAwait(false);
        var ids = documents.Select(o => o.Id).ToList();
        var rows = (await salesOrderItems.ListAsync(i => ids.Contains(i.SalesOrderId) && i.ProductId != null, cancellationToken).ConfigureAwait(false)).ToLookup(i => i.SalesOrderId);
        return
        [
            .. documents.Select(order => new RmaSource(
                RmaEngineSourceTypes.SalesOrder,
                order.Id,
                order.OrderNumber,
                order.Date,
                order.ContactId,
                country,
                order.Currency,
                rows[order.Id].ToDictionary(i => i.Id, i => new RmaSourceLine(i.Id, i.ProductId!.Value, i.Description, i.Quantity, RmaRounding.Net(i.UnitPrice, i.DiscountPercentage), i.TaxRate)))),
        ];
    }

    private async Task<string> TenantCountryAsync(CancellationToken cancellationToken)
    {
        var tenant = tenants.TenantId is { } id ? await tenantRecords.GetByIdAsync(id, cancellationToken).ConfigureAwait(false) : null;
        return RmaEngineCountries.FromJurisdiction(tenant?.Country);
    }
}
