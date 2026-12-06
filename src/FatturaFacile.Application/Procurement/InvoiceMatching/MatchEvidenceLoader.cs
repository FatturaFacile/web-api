// <copyright file="MatchEvidenceLoader.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Procurement;
using FatturaFacile.Domain.Purchases;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Procurement.InvoiceMatching;

/// <summary>
/// Reads what the engine needs to evaluate an invoice against an order: the order lines with their catalogue data, the goods
/// received, what the other cleared invoices billed, the price factor between the currencies and the tolerances.
/// </summary>
/// <param name="orderLines">The order lines.</param>
/// <param name="catalogs">The supplier catalogue.</param>
/// <param name="received">The reader of the goods received.</param>
/// <param name="cleared">The reader of the other cleared invoices.</param>
/// <param name="tenants">The tenants (the accounting currency is the default currency).</param>
/// <param name="tolerances">The tolerance book loader.</param>
public sealed class MatchEvidenceLoader(
    IRepository<PurchaseOrderLine> orderLines,
    IRepository<SupplierCatalog> catalogs,
    ReceivedQuantityReader received,
    ClearedInvoiceReader cleared,
    IRepository<Tenant> tenants,
    ToleranceBookLoader tolerances)
{
    private const string FallbackCurrency = "EUR";

    /// <summary>
    /// Computes the factor that turns an order price into the currency of the invoice, through the accounting currency of the
    /// tenant (Laravel "InvoiceMatchingEngine::priceFactor").
    /// </summary>
    /// <param name="invoiceCurrency">The currency of the invoice.</param>
    /// <param name="invoiceRate">The rate of the invoice to the accounting currency.</param>
    /// <param name="order">The order.</param>
    /// <param name="accounting">The accounting currency.</param>
    /// <returns>The factor, or <see langword="null"/> when a rate is missing.</returns>
    public static decimal? PriceFactor(string invoiceCurrency, decimal? invoiceRate, PurchaseOrder order, string accounting)
    {
        ArgumentNullException.ThrowIfNull(order);
        if (string.Equals(invoiceCurrency, order.Currency, StringComparison.OrdinalIgnoreCase))
        {
            return 1m;
        }

        var orderRate = string.Equals(order.Currency, accounting, StringComparison.OrdinalIgnoreCase) ? 1m : order.ExchangeRate;
        var rate = string.Equals(invoiceCurrency, accounting, StringComparison.OrdinalIgnoreCase) ? 1m : invoiceRate ?? 0m;
        return orderRate > 0m && rate > 0m ? MatchAmounts.Divide(orderRate, rate, 6) : null;
    }

    /// <summary>
    /// Loads the evidence of one invoice against one order.
    /// </summary>
    /// <param name="invoice">The invoice.</param>
    /// <param name="lines">The invoice lines.</param>
    /// <param name="order">The order.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The evidence.</returns>
    public Task<MatchEvidence> LoadAsync(PassiveInvoice invoice, IReadOnlyList<PassiveInvoiceLine> lines, PurchaseOrder order, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(invoice);
        ArgumentNullException.ThrowIfNull(lines);
        ArgumentNullException.ThrowIfNull(order);
        return LoadCoreAsync(invoice, lines, order, cancellationToken);
    }

    private async Task<MatchEvidence> LoadCoreAsync(PassiveInvoice invoice, IReadOnlyList<PassiveInvoiceLine> lines, PurchaseOrder order, CancellationToken cancellationToken)
    {
        var orderLineRows = (await orderLines.ListAsync(l => l.PurchaseOrderId == order.Id, cancellationToken).ConfigureAwait(false)).OrderBy(l => l.LineNumber).ToList();
        var catalogIds = orderLineRows.Select(l => l.SupplierCatalogId).OfType<Guid>().Distinct().ToList();
        var catalogRows = (await catalogs.ListAsync(c => catalogIds.Contains(c.Id), cancellationToken).ConfigureAwait(false)).ToDictionary(c => c.Id);
        var matchOrderLines = orderLineRows.ConvertAll(l =>
        {
            var catalog = l.SupplierCatalogId is { } id ? catalogRows.GetValueOrDefault(id) : null;
            return new MatchOrderLine(l, catalog?.SupplierPartNumber, catalog?.InternalSku, catalog?.ItemCategory);
        });
        var receivedQuantities = await received.ReadAsync(order.Id, cancellationToken).ConfigureAwait(false);
        var (previously, header) = await cleared.ReadAsync(order.Id, invoice.Id, cancellationToken).ConfigureAwait(false);
        var accounting = await AccountingCurrencyAsync(order, cancellationToken).ConfigureAwait(false);
        var book = await tolerances.LoadAsync(order.SupplierId, cancellationToken).ConfigureAwait(false);
        return new MatchEvidence(invoice, lines, order, matchOrderLines, receivedQuantities, previously, header, PriceFactor(invoice.Currency, invoice.ExchangeRate, order, accounting), book);
    }

    private async Task<string> AccountingCurrencyAsync(PurchaseOrder order, CancellationToken cancellationToken)
    {
        var tenant = order.TenantId is { } id ? await tenants.GetByIdAsync(id, cancellationToken).ConfigureAwait(false) : null;
        return tenant?.DefaultCurrency ?? FallbackCurrency;
    }
}
