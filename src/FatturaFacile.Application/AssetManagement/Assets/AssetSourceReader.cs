// <copyright file="AssetSourceReader.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.AssetManagement.Common;
using FatturaFacile.Domain.AssetManagement;
using FatturaFacile.Domain.Purchases;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.AssetManagement.Assets;

/// <summary>
/// Reads the purchase document line an asset is registered from (Laravel "AssetLifecycleService::invoiceLineSource" and
/// "orderItemSource"). A line of another company reads as not found.
/// </summary>
/// <param name="lines">The supplier invoice lines.</param>
/// <param name="invoices">The supplier invoices.</param>
/// <param name="items">The purchase order items.</param>
/// <param name="orders">The purchase orders.</param>
public sealed class AssetSourceReader(
    IRepository<PassiveInvoiceLine> lines,
    IRepository<PassiveInvoice> invoices,
    IRepository<PurchaseOrderItem> items,
    IRepository<PurchaseOrder> orders)
{
    private const string DefaultCurrency = "EUR";

    /// <summary>Reads a line.</summary>
    /// <param name="sourceType">The kind of line (see <see cref="AssetSourceTypes"/>).</param>
    /// <param name="sourceId">The line.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The data of the line.</returns>
    /// <exception cref="FatturaFacile.Domain.Exceptions.FieldRuleViolationException">The line does not exist in the company.</exception>
    public Task<AssetSource> ReadAsync(string sourceType, Guid sourceId, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(sourceType);
        return string.Equals(sourceType, AssetSourceTypes.PassiveInvoiceLine, StringComparison.Ordinal)
            ? ReadInvoiceLineAsync(sourceId, cancellationToken)
            : ReadOrderItemAsync(sourceId, cancellationToken);
    }

    private static string CurrencyOf(string? currency) => string.IsNullOrWhiteSpace(currency) ? DefaultCurrency : currency;

    private async Task<AssetSource> ReadInvoiceLineAsync(Guid sourceId, CancellationToken cancellationToken)
    {
        var line = await lines.GetByIdAsync(sourceId, cancellationToken).ConfigureAwait(false) ?? throw AssetManagementErrors.SourceNotFound(AssetSourceTypes.PassiveInvoiceLine);
        var invoice = await invoices.GetByIdAsync(line.PassiveInvoiceId, cancellationToken).ConfigureAwait(false) ?? throw AssetManagementErrors.SourceNotFound(AssetSourceTypes.PassiveInvoiceLine);
        return new AssetSource(
            line.Description,
            line.LineTotal,
            invoice.SupplierId,
            PurchaseOrderId: null,
            PurchaseOrderItemId: null,
            invoice.Id,
            line.Id,
            invoice.InvoiceNumber,
            line.CostAccountId,
            invoice.Date,
            CurrencyOf(invoice.Currency));
    }

    private async Task<AssetSource> ReadOrderItemAsync(Guid sourceId, CancellationToken cancellationToken)
    {
        var item = await items.GetByIdAsync(sourceId, cancellationToken).ConfigureAwait(false) ?? throw AssetManagementErrors.SourceNotFound(AssetSourceTypes.PurchaseOrderItem);
        var order = await orders.GetByIdAsync(item.PurchaseOrderId, cancellationToken).ConfigureAwait(false) ?? throw AssetManagementErrors.SourceNotFound(AssetSourceTypes.PurchaseOrderItem);
        return new AssetSource(
            item.Description,
            item.LineTotal,
            order.SupplierId,
            order.Id,
            item.Id,
            PurchaseInvoiceId: null,
            PurchaseInvoiceLineId: null,
            PurchaseInvoiceNumber: null,
            CostAccountId: null,
            order.Date,
            CurrencyOf(order.Currency));
    }
}
