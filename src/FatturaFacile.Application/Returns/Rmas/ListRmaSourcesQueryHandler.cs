// <copyright file="ListRmaSourcesQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Returns.Common;
using FatturaFacile.Application.Returns.CustomerReturns;
using FatturaFacile.Application.Sales.Documents;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Returns;
using FatturaFacile.Domain.Sales;
using MediatR;

namespace FatturaFacile.Application.Returns.Rmas;

/// <summary>
/// Handles <see cref="ListRmaSourcesQuery"/> (Laravel "RmaService::sources"): the latest invoices and the confirmed sales orders of
/// a customer with the quantity of every line that can still be returned and whether the return window is still open.
/// </summary>
/// <param name="invoices">The invoices.</param>
/// <param name="invoiceItems">The invoice lines.</param>
/// <param name="salesOrders">The sales orders.</param>
/// <param name="salesOrderItems">The sales order lines.</param>
/// <param name="returned">The quantities other returns took back.</param>
/// <param name="settings">The settings of the returns.</param>
/// <param name="calendar">The calendar of the company.</param>
/// <param name="executor">The query executor.</param>
public sealed class ListRmaSourcesQueryHandler(
    IRepository<Invoice> invoices,
    IRepository<InvoiceItem> invoiceItems,
    IRepository<SalesOrder> salesOrders,
    IRepository<SalesOrderItem> salesOrderItems,
    RmaReturnedQuantities returned,
    ReturnsSettingsProvider settings,
    ITenantCalendar calendar,
    IQueryExecutor executor) : IRequestHandler<ListRmaSourcesQuery, IReadOnlyList<RmaSourceDto>>
{
    private const int MaxDocuments = 50;

    /// <inheritdoc/>
    public Task<IReadOnlyList<RmaSourceDto>> Handle(ListRmaSourcesQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(Guid.Parse(request.ContactId!), cancellationToken);
    }

    private static bool WithinWindow(DateOnly date, int window, DateOnly today) => date.AddDays(window) >= today;

    private static decimal NetPrice(decimal unitPrice, decimal discount) => ReturnEligibilityCalculator.Fourth(unitPrice * (1m - (discount / 100m)));

    private async Task<IReadOnlyList<RmaSourceDto>> HandleCoreAsync(Guid contactId, CancellationToken cancellationToken)
    {
        var setting = await settings.EnsureAsync(cancellationToken).ConfigureAwait(false);
        var window = setting.ReturnWindowDays > 0 ? setting.ReturnWindowDays : ReturnsSetting.DefaultWindowDays;
        var today = await calendar.TodayAsync(cancellationToken).ConfigureAwait(false);
        var sources = new List<RmaSourceDto>();

        var documents = await executor.ToListAsync(
            invoices.Query()
                .Where(i => i.ContactId == contactId && i.InvoiceType != InvoiceTypes.CreditNote && i.InvoiceType != InvoiceTypes.Proforma)
                .OrderByDescending(i => i.Date)
                .Take(MaxDocuments),
            cancellationToken).ConfigureAwait(false);
        var documentIds = documents.Select(i => i.Id).ToList();
        var rows = (await invoiceItems.ListAsync(i => documentIds.Contains(i.InvoiceId) && i.ProductId != null, cancellationToken).ConfigureAwait(false)).ToLookup(i => i.InvoiceId);
        foreach (var invoice in documents)
        {
            var lines = new List<RmaSourceLineDto>();
            foreach (var item in rows[invoice.Id])
            {
                lines.Add(await LineAsync(new SourceLine(item.Id, item.ProductId!.Value, item.Description, item.Quantity, NetPrice(item.UnitPrice, item.DiscountPercentage)), invoiceItemId: item.Id, salesOrderItemId: null, cancellationToken).ConfigureAwait(false));
            }

            sources.Add(new RmaSourceDto("invoice", invoice.Id, invoice.InvoiceNumber, invoice.Date, WithinWindow(invoice.Date, window, today), lines));
        }

        var orders = await executor.ToListAsync(
            salesOrders.Query()
                .Where(o => o.ContactId == contactId && o.Status != SalesOrderStatus.Draft && o.Status != SalesOrderStatus.Cancelled)
                .OrderByDescending(o => o.Date)
                .Take(MaxDocuments),
            cancellationToken).ConfigureAwait(false);
        var orderIds = orders.Select(o => o.Id).ToList();
        var orderRows = (await salesOrderItems.ListAsync(i => orderIds.Contains(i.SalesOrderId) && i.ProductId != null, cancellationToken).ConfigureAwait(false)).ToLookup(i => i.SalesOrderId);
        foreach (var order in orders)
        {
            var lines = new List<RmaSourceLineDto>();
            foreach (var item in orderRows[order.Id])
            {
                lines.Add(await LineAsync(new SourceLine(item.Id, item.ProductId!.Value, item.Description, item.Quantity, NetPrice(item.UnitPrice, item.DiscountPercentage)), invoiceItemId: null, salesOrderItemId: item.Id, cancellationToken).ConfigureAwait(false));
            }

            sources.Add(new RmaSourceDto("sales_order", order.Id, order.OrderNumber, order.Date, WithinWindow(order.Date, window, today), lines));
        }

        return sources;
    }

    private async Task<RmaSourceLineDto> LineAsync(SourceLine source, Guid? invoiceItemId, Guid? salesOrderItemId, CancellationToken cancellationToken)
    {
        var already = await returned.OfAsync(invoiceItemId, salesOrderItemId, exceptRmaId: null, cancellationToken).ConfigureAwait(false);
        return new RmaSourceLineDto(
            source.ItemId,
            source.ProductId,
            source.Description,
            ReturnEligibilityCalculator.Fourth(source.Sold),
            ReturnEligibilityCalculator.Fourth(already),
            ReturnEligibilityCalculator.Fourth(Math.Max(0m, source.Sold - already)),
            source.Price);
    }

    private sealed record SourceLine(Guid ItemId, Guid ProductId, string Description, decimal Sold, decimal Price);
}
