// <copyright file="FxCommercialItems.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.FxHedging;
using FatturaFacile.Domain.Purchases;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;

namespace FatturaFacile.Application.FxHedging.Common;

/// <summary>
/// Reads the open amount of the commercial documents an FX contract can be allocated to (Laravel "CommercialItemResolver"): customer invoices and
/// confirmed sales orders (the company sells the currency: receivable side), supplier invoices and purchase orders (the company buys it: payable side).
/// </summary>
/// <param name="invoices">The customer invoices.</param>
/// <param name="passiveInvoices">The supplier invoices.</param>
/// <param name="salesOrders">The sales orders.</param>
/// <param name="salesOrderItems">The lines of the sales orders.</param>
/// <param name="purchaseOrders">The purchase orders.</param>
/// <param name="allocations">The allocations.</param>
public sealed class FxCommercialItems(
    IRepository<Invoice> invoices,
    IRepository<PassiveInvoice> passiveInvoices,
    IRepository<SalesOrder> salesOrders,
    IRepository<SalesOrderItem> salesOrderItems,
    IRepository<PurchaseOrder> purchaseOrders,
    IRepository<FxContractAllocation> allocations)
{
    private static readonly string[] OpenSalesOrderStatuses =
    [
        SalesOrderStatus.Confirmed,
        SalesOrderStatus.Approved,
        SalesOrderStatus.InProduction,
        SalesOrderStatus.InFulfillment,
        SalesOrderStatus.Shipped,
    ];

    private static readonly string[] OpenPurchaseOrderStatuses = [PurchaseOrderStatus.Sent, PurchaseOrderStatus.Confirmed, PurchaseOrderStatus.PartiallyReceived];

    /// <summary>Tells whether the type of a document is on the payable side: the company buys the currency.</summary>
    /// <param name="itemType">The type of the document.</param>
    /// <returns><see langword="true"/> for a supplier invoice and a purchase order.</returns>
    public static bool IsPayable(string itemType) =>
        string.Equals(itemType, FxCommercialItemTypes.SupplierInvoice, StringComparison.Ordinal) || string.Equals(itemType, FxCommercialItemTypes.PurchaseOrder, StringComparison.Ordinal);

    /// <summary>Computes the share of an order already invoiced, by value: the lines weigh by their total and count by the fraction of their quantity invoiced.</summary>
    /// <param name="lines">The lines of the order.</param>
    /// <returns>The share, from zero to one.</returns>
    public static decimal InvoicedShare(IReadOnlyList<SalesOrderItem> lines)
    {
        var total = lines.Sum(l => l.LineTotal);
        if (total <= 0m)
        {
            return 0m;
        }

        var invoiced = lines.Sum(l => l.Quantity > 0m ? l.LineTotal * Math.Min(1m, l.QuantityInvoiced / l.Quantity) : 0m);
        return Math.Min(1m, invoiced / total);
    }

    /// <summary>Finds a document and its open amount.</summary>
    /// <param name="itemType">The type of the document.</param>
    /// <param name="id">The identifier of the document.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The document and its open amount.</returns>
    /// <exception cref="EntityNotFoundException">The document does not exist.</exception>
    /// <exception cref="BusinessRuleViolationException">The document is not open.</exception>
    public async Task<FxCommercialItem> ResolveAsync(string itemType, Guid id, CancellationToken cancellationToken)
    {
        var item = itemType switch
        {
            FxCommercialItemTypes.CustomerInvoice => await CustomerInvoiceAsync(id, cancellationToken).ConfigureAwait(false),
            FxCommercialItemTypes.SupplierInvoice => await SupplierInvoiceAsync(id, cancellationToken).ConfigureAwait(false),
            FxCommercialItemTypes.SalesOrder => await SalesOrderAsync(id, cancellationToken).ConfigureAwait(false),
            _ => await PurchaseOrderAsync(id, cancellationToken).ConfigureAwait(false),
        };
        return item.Outstanding > 0m ? item : throw FxHedgingErrors.ItemNotOpen(item.Reference ?? string.Empty);
    }

    /// <summary>Adds up what other open allocations already took of a document.</summary>
    /// <param name="itemType">The type of the document.</param>
    /// <param name="id">The identifier of the document.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The amount allocated and not settled yet.</returns>
    public async Task<decimal> AllocatedElsewhereAsync(string itemType, Guid id, CancellationToken cancellationToken)
    {
        var open = await allocations.ListAsync(a => a.ItemType == itemType && a.ItemId == id && a.Status == FxAllocationStatuses.Open, cancellationToken).ConfigureAwait(false);
        return FxFormat.Money(open.Sum(a => a.AllocatedAmount - a.SettledAmount));
    }

    private async Task<FxCommercialItem> CustomerInvoiceAsync(Guid id, CancellationToken cancellationToken)
    {
        var row = await invoices.GetByIdAsync(id, cancellationToken).ConfigureAwait(false) ?? throw FxHedgingErrors.ItemNotFound();
        return new FxCommercialItem(row.Currency.ToUpperInvariant(), FxFormat.Money(row.TotalGross - row.TotalPaid), row.InvoiceNumber, row.DueDate ?? row.Date);
    }

    private async Task<FxCommercialItem> SupplierInvoiceAsync(Guid id, CancellationToken cancellationToken)
    {
        var row = await passiveInvoices.GetByIdAsync(id, cancellationToken).ConfigureAwait(false) ?? throw FxHedgingErrors.ItemNotFound();
        return new FxCommercialItem(row.Currency.ToUpperInvariant(), FxFormat.Money(row.TotalAmount - row.TotalPaid), row.InvoiceNumber, row.DueDate ?? row.Date);
    }

    private async Task<FxCommercialItem> SalesOrderAsync(Guid id, CancellationToken cancellationToken)
    {
        var row = await salesOrders.GetByIdAsync(id, cancellationToken).ConfigureAwait(false) ?? throw FxHedgingErrors.ItemNotFound();
        if (!OpenSalesOrderStatuses.Contains(row.Status, StringComparer.Ordinal))
        {
            throw FxHedgingErrors.ItemNotOpen(row.OrderNumber);
        }

        var lines = await salesOrderItems.ListAsync(i => i.SalesOrderId == id, cancellationToken).ConfigureAwait(false);
        var open = 1m - InvoicedShare(lines);
        return new FxCommercialItem(row.Currency.ToUpperInvariant(), FxFormat.Money(row.TotalGross * open), row.OrderNumber, row.RequestedDeliveryDate ?? row.DueDate ?? row.Date);
    }

    private async Task<FxCommercialItem> PurchaseOrderAsync(Guid id, CancellationToken cancellationToken)
    {
        var row = await purchaseOrders.GetByIdAsync(id, cancellationToken).ConfigureAwait(false) ?? throw FxHedgingErrors.ItemNotFound();
        var reference = row.PoNumber ?? row.OrderNumber;
        if (!OpenPurchaseOrderStatuses.Contains(row.Status, StringComparer.Ordinal))
        {
            throw FxHedgingErrors.ItemNotOpen(reference);
        }

        var invoiced = (await passiveInvoices.ListAsync(i => i.PurchaseOrderId == id, cancellationToken).ConfigureAwait(false)).Sum(i => i.TotalAmount);
        return new FxCommercialItem(
            row.Currency.ToUpperInvariant(),
            FxFormat.Money(row.TotalGross - invoiced),
            reference,
            row.PromisedDeliveryDate ?? row.ExpectedDeliveryDate ?? row.DeliveryDueDate ?? row.Date);
    }
}
