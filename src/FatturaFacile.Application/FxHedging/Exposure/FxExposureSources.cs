// <copyright file="FxExposureSources.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.FxHedging.Common;
using FatturaFacile.Domain.Banking;
using FatturaFacile.Domain.Purchases;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;

namespace FatturaFacile.Application.FxHedging.Exposure;

/// <summary>
/// Collects the foreign currency positions of the company in real time (Laravel "ComputeNetCurrencyExposureAndHedgeRatioHandler": bank balances, open
/// customer invoices and confirmed sales orders, open supplier invoices and confirmed purchase orders) and the signed positions of the active hedges.
/// Sales orders and purchase orders count only for the part not yet invoiced, so a document is never counted twice.
/// </summary>
/// <param name="bankAccounts">The bank accounts.</param>
/// <param name="invoices">The customer invoices.</param>
/// <param name="salesOrders">The sales orders.</param>
/// <param name="salesOrderItems">The lines of the sales orders.</param>
/// <param name="passiveInvoices">The supplier invoices.</param>
/// <param name="purchaseOrders">The purchase orders.</param>
/// <param name="executor">The query executor.</param>
public sealed class FxExposureSources(
    IRepository<BankAccount> bankAccounts,
    IRepository<Invoice> invoices,
    IRepository<SalesOrder> salesOrders,
    IRepository<SalesOrderItem> salesOrderItems,
    IRepository<PassiveInvoice> passiveInvoices,
    IRepository<PurchaseOrder> purchaseOrders,
    IQueryExecutor executor)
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

    /// <summary>Lists the positions of the company in the currencies it holds.</summary>
    /// <param name="asOf">The day the exposure is computed for; bank balances fall on it.</param>
    /// <param name="reporting">The reporting currency, used for a document without a currency.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The positions.</returns>
    public async Task<IReadOnlyList<FxExposureItem>> ItemsAsync(DateOnly asOf, string reporting, CancellationToken cancellationToken)
    {
        var items = new List<FxExposureItem>();
        foreach (var bank in await executor.ToListAsync(bankAccounts.Query().Where(b => b.IsActive).Select(b => new { b.Currency, b.CurrentBalance }), cancellationToken).ConfigureAwait(false))
        {
            items.Add(new FxExposureItem(bank.Currency, asOf, FxExposureKinds.Bank, bank.CurrentBalance));
        }

        var openInvoices = invoices.Query().Where(i => i.InvoiceType != InvoiceTypes.Proforma && i.Status != InvoiceStatuses.Draft && i.PaymentStatus != InvoiceStatuses.Paid)
            .Select(i => new { i.Currency, i.DueDate, i.Date, i.TotalGross, i.TotalPaid, i.InvoiceType });
        foreach (var row in await executor.ToListAsync(openInvoices, cancellationToken).ConfigureAwait(false))
        {
            var open = row.TotalGross - row.TotalPaid;
            var signed = string.Equals(row.InvoiceType, InvoiceTypes.CreditNote, StringComparison.Ordinal) ? -Math.Abs(open) : open;
            items.Add(new FxExposureItem(Currency(row.Currency, reporting), row.DueDate ?? row.Date, FxExposureKinds.Receivable, signed));
        }

        var orders = await executor.ToListAsync(
            salesOrders.Query().Where(o => OpenSalesOrderStatuses.Contains(o.Status)).Select(o => new { o.Id, o.Currency, o.TotalGross, o.RequestedDeliveryDate, o.DueDate, o.Date }),
            cancellationToken).ConfigureAwait(false);
        var ids = orders.Select(o => o.Id).ToList();
        var lines = ids.Count == 0 ? [] : await salesOrderItems.ListAsync(i => ids.Contains(i.SalesOrderId), cancellationToken).ConfigureAwait(false);
        foreach (var order in orders)
        {
            var open = order.TotalGross * (1m - FxCommercialItems.InvoicedShare([.. lines.Where(l => l.SalesOrderId == order.Id)]));
            if (open > 0m)
            {
                items.Add(new FxExposureItem(Currency(order.Currency, reporting), order.RequestedDeliveryDate ?? order.DueDate ?? order.Date, FxExposureKinds.SalesOrder, open));
            }
        }

        var payables = passiveInvoices.Query().Where(i => i.PaymentStatus != PassiveInvoiceStatuses.Paid)
            .Select(i => new { i.Currency, i.DueDate, i.Date, i.TotalAmount, i.TotalPaid, i.DocumentType });
        foreach (var row in await executor.ToListAsync(payables, cancellationToken).ConfigureAwait(false))
        {
            var open = row.TotalAmount - row.TotalPaid;
            var signed = string.Equals(row.DocumentType, PassiveInvoiceStatuses.CreditNoteDocumentType, StringComparison.Ordinal) ? -Math.Abs(open) : open;
            items.Add(new FxExposureItem(Currency(row.Currency, reporting), row.DueDate ?? row.Date, FxExposureKinds.Payable, signed));
        }

        await AddPurchaseOrdersAsync(items, reporting, cancellationToken).ConfigureAwait(false);
        return items;
    }

    /// <summary>
    /// Computes the gross margin of the last twelve months per currency: the net revenue of the customer invoices less the net cost of the supplier invoices.
    /// </summary>
    /// <param name="asOf">The end of the period.</param>
    /// <param name="reporting">The reporting currency, used for a document without a currency.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The margin per currency.</returns>
    public async Task<IReadOnlyDictionary<string, decimal>> MarginsAsync(DateOnly asOf, string reporting, CancellationToken cancellationToken)
    {
        var from = asOf.AddYears(-1);
        var margins = new SortedDictionary<string, decimal>(StringComparer.Ordinal);
        var sales = invoices.Query().Where(i => i.Date >= from && i.Date <= asOf && i.InvoiceType != InvoiceTypes.Proforma && i.Status != InvoiceStatuses.Draft)
            .Select(i => new { i.Currency, i.TotalNet, i.InvoiceType });
        foreach (var row in await executor.ToListAsync(sales, cancellationToken).ConfigureAwait(false))
        {
            var currency = Currency(row.Currency, reporting);
            var net = string.Equals(row.InvoiceType, InvoiceTypes.CreditNote, StringComparison.Ordinal) ? -Math.Abs(row.TotalNet) : row.TotalNet;
            margins[currency] = margins.GetValueOrDefault(currency) + net;
        }

        var costs = passiveInvoices.Query().Where(i => i.Date >= from && i.Date <= asOf).Select(i => new { i.Currency, i.TotalNet, i.DocumentType });
        foreach (var row in await executor.ToListAsync(costs, cancellationToken).ConfigureAwait(false))
        {
            var currency = Currency(row.Currency, reporting);
            var net = string.Equals(row.DocumentType, PassiveInvoiceStatuses.CreditNoteDocumentType, StringComparison.Ordinal) ? -Math.Abs(row.TotalNet) : row.TotalNet;
            margins[currency] = margins.GetValueOrDefault(currency) - net;
        }

        return margins.ToDictionary(m => m.Key, m => FxFormat.Money(m.Value), StringComparer.Ordinal);
    }

    private static string Currency(string? code, string reporting) => string.IsNullOrWhiteSpace(code) ? reporting : code.ToUpperInvariant();

    private async Task AddPurchaseOrdersAsync(List<FxExposureItem> items, string reporting, CancellationToken cancellationToken)
    {
        var linked = await executor.ToListAsync(
            passiveInvoices.Query().Where(i => i.PurchaseOrderId != null).Select(i => new { OrderId = i.PurchaseOrderId!.Value, i.TotalAmount }),
            cancellationToken).ConfigureAwait(false);
        var invoiced = linked.GroupBy(i => i.OrderId).ToDictionary(g => g.Key, g => g.Sum(i => i.TotalAmount));
        var orders = purchaseOrders.Query().Where(o => OpenPurchaseOrderStatuses.Contains(o.Status))
            .Select(o => new { o.Id, o.Currency, o.TotalGross, o.PromisedDeliveryDate, o.ExpectedDeliveryDate, o.DeliveryDueDate, o.Date });
        foreach (var order in await executor.ToListAsync(orders, cancellationToken).ConfigureAwait(false))
        {
            var open = order.TotalGross - invoiced.GetValueOrDefault(order.Id);
            if (open > 0m)
            {
                var date = order.PromisedDeliveryDate ?? order.ExpectedDeliveryDate ?? order.DeliveryDueDate ?? order.Date;
                items.Add(new FxExposureItem(Currency(order.Currency, reporting), date, FxExposureKinds.PurchaseOrder, open));
            }
        }
    }
}
