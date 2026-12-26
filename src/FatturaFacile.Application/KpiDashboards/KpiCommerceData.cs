// <copyright file="KpiCommerceData.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Analytics;
using FatturaFacile.Domain.Catalog;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Purchases;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;

namespace FatturaFacile.Application.KpiDashboards;

/// <summary>Sales and supplier invoices, read once per request.</summary>
/// <param name="invoices">The sales invoices.</param>
/// <param name="invoiceItems">The invoice lines.</param>
/// <param name="passiveInvoices">The supplier invoices.</param>
/// <param name="products">The products.</param>
/// <param name="contacts">The contacts.</param>
/// <param name="session">The request context.</param>
public sealed class KpiCommerceData(
    IRepository<Invoice> invoices,
    IRepository<InvoiceItem> invoiceItems,
    IRepository<PassiveInvoice> passiveInvoices,
    IRepository<CatalogProduct> products,
    IRepository<Contact> contacts,
    KpiSession session)
{
    private const string DraftStatus = "draft";
    private const string CancelledStatus = "cancelled";
    private const string VoidStatus = "void";

    private static readonly string[] CreditNoteTypes = [PassiveInvoiceStatuses.CreditNoteDocumentType, "TD08"];

    private Task<IReadOnlyList<KpiSale>>? _sales;
    private Task<IReadOnlyList<KpiPurchase>>? _purchases;
    private Task<IReadOnlyList<KpiSaleLine>>? _saleLines;

    /// <summary>The issued sales invoices; proformas, drafts and cancelled documents are left out.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The records.</returns>
    public Task<IReadOnlyList<KpiSale>> SalesAsync(CancellationToken cancellationToken) => _sales ??= ReadSalesAsync(cancellationToken);

    /// <summary>The supplier invoices.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The records.</returns>
    public Task<IReadOnlyList<KpiPurchase>> PurchasesAsync(CancellationToken cancellationToken) => _purchases ??= ReadPurchasesAsync(cancellationToken);

    /// <summary>The lines of the issued sales invoices.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The records.</returns>
    public Task<IReadOnlyList<KpiSaleLine>> SaleLinesAsync(CancellationToken cancellationToken) => _saleLines ??= ReadSaleLinesAsync(cancellationToken);

    /// <summary>The names of products.</summary>
    /// <param name="ids">The products.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The names.</returns>
    public async Task<IReadOnlyDictionary<Guid, string>> ProductNamesAsync(IReadOnlyCollection<Guid> ids, CancellationToken cancellationToken)
    {
        var rows = await products.ListAsync(p => ids.Contains(p.Id), cancellationToken).ConfigureAwait(false);
        return rows.ToDictionary(p => p.Id, p => p.Name);
    }

    /// <summary>The contacts of some identifiers.</summary>
    /// <param name="ids">The contact identifiers.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The contacts.</returns>
    public async Task<IReadOnlyDictionary<Guid, Contact>> ContactsAsync(IReadOnlyCollection<Guid> ids, CancellationToken cancellationToken)
    {
        var rows = await contacts.ListAsync(c => ids.Contains(c.Id), cancellationToken).ConfigureAwait(false);
        return rows.ToDictionary(c => c.Id);
    }

    private async Task<IReadOnlyList<KpiSale>> ReadSalesAsync(CancellationToken cancellationToken)
    {
        var currency = await session.CurrencyAsync(cancellationToken).ConfigureAwait(false);
        var rows = await invoices.ListAsync(
            i => i.InvoiceType != InvoiceTypes.Proforma && i.Status != DraftStatus && i.Status != CancelledStatus && i.Status != VoidStatus,
            cancellationToken).ConfigureAwait(false);
        return
        [
            .. rows.Select(i =>
            {
                var sign = i.IsCreditNote ? -1m : 1m;
                var rate = KpiAmounts.Factor(i.Currency, i.ExchangeRate, currency) ?? 1m;
                var open = string.Equals(i.PaymentStatus, InvoiceStatuses.Paid, StringComparison.Ordinal) ? 0m : Math.Max(0m, i.OutstandingAmount);
                return new KpiSale(
                    i.Id,
                    i.InvoiceNumber,
                    i.Date,
                    i.DueDate ?? i.Date,
                    i.ContactId,
                    i.Currency,
                    rate,
                    sign,
                    i.TotalNet,
                    i.TotalGross,
                    i.TotalPaid,
                    i.PaymentStatus,
                    i.Jurisdiction,
                    sign * Math.Abs(i.TotalNet) * rate,
                    sign * Math.Abs(i.TotalTax) * rate,
                    sign * open * rate);
            }),
        ];
    }

    private async Task<IReadOnlyList<KpiPurchase>> ReadPurchasesAsync(CancellationToken cancellationToken)
    {
        var currency = await session.CurrencyAsync(cancellationToken).ConfigureAwait(false);
        var rows = await passiveInvoices.ListAsync(predicate: null, cancellationToken).ConfigureAwait(false);
        return
        [
            .. rows.Select(i =>
            {
                var sign = CreditNoteTypes.Contains(i.DocumentType, StringComparer.Ordinal) ? -1m : 1m;
                var rate = KpiAmounts.Factor(i.Currency, i.ExchangeRate, currency) ?? 1m;
                var open = string.Equals(i.PaymentStatus, PassiveInvoiceStatuses.Paid, StringComparison.Ordinal) ? 0m : Math.Max(0m, i.OpenAmount);
                return new KpiPurchase(
                    i.Id,
                    i.InvoiceNumber,
                    i.Date,
                    i.DueDate ?? i.Date,
                    i.SupplierId,
                    i.Currency,
                    i.TotalAmount,
                    i.TotalPaid,
                    i.PaymentStatus,
                    sign * Math.Abs(i.TotalNet) * rate,
                    sign * Math.Abs(i.TotalTax) * rate,
                    sign * open * rate);
            }),
        ];
    }

    private async Task<IReadOnlyList<KpiSaleLine>> ReadSaleLinesAsync(CancellationToken cancellationToken)
    {
        var sales = (await SalesAsync(cancellationToken).ConfigureAwait(false)).ToDictionary(s => s.Id);
        var rows = await invoiceItems.ListAsync(predicate: null, cancellationToken).ConfigureAwait(false);
        var ids = rows.Where(l => l.ProductId != null).Select(l => l.ProductId!.Value).Distinct().ToList();
        var costs = (await products.ListAsync(p => ids.Contains(p.Id), cancellationToken).ConfigureAwait(false)).ToDictionary(p => p.Id, p => p.CostPrice);
        return
        [
            .. rows.Where(l => sales.ContainsKey(l.InvoiceId)).Select(l =>
            {
                var sale = sales[l.InvoiceId];
                var cost = l.ProductId is { } product ? costs.GetValueOrDefault(product) : 0m;
                return new KpiSaleLine(
                    sale.Id,
                    sale.Date,
                    sale.ContactId,
                    l.ProductId,
                    sale.Sign * Math.Abs(l.LineTotal) * sale.ExchangeRate,
                    sale.Sign * Math.Abs(l.Quantity) * cost * sale.ExchangeRate);
            }),
        ];
    }
}
