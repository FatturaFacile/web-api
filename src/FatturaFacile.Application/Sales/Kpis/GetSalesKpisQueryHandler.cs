// <copyright file="GetSalesKpisQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Sales.Documents;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;
using MediatR;

namespace FatturaFacile.Application.Sales.Kpis;

/// <summary>
/// Handles <see cref="GetSalesKpisQuery"/> (Laravel "SalesKpiService::compute"): indicators read from the sales documents
/// without stored aggregates. The order backlog covers the open orders (confirmed up to in fulfillment, on hold included) and
/// the net value of what they still have to deliver; the fill rate covers the orders dated in the period; the quote conversion
/// covers the quotes dated in the period (superseded revisions left out); the returns are the ones dated in the period.
/// </summary>
/// <param name="orders">The order repository.</param>
/// <param name="orderItems">The order line repository.</param>
/// <param name="quotes">The quote repository.</param>
/// <param name="returns">The sales return repository.</param>
public sealed class GetSalesKpisQueryHandler(
    IRepository<SalesOrder> orders,
    IRepository<SalesOrderItem> orderItems,
    IRepository<Quote> quotes,
    IRepository<SalesReturn> returns)
    : IRequestHandler<GetSalesKpisQuery, SalesKpisDto>
{
    /// <summary>
    /// The status a converted quote may carry, counted as accepted.
    /// </summary>
    public const string ConvertedQuoteStatus = "converted";

    private static readonly string[] OpenOrderStatuses =
    [
        SalesOrderStatus.Confirmed,
        SalesOrderStatus.Approved,
        SalesOrderStatus.OnHold,
        SalesOrderStatus.InProduction,
        SalesOrderStatus.InFulfillment,
    ];

    private static readonly string[] ExcludedFromFillRate = [SalesOrderStatus.Draft, SalesOrderStatus.Cancelled, SalesOrderStatus.Rejected];

    /// <inheritdoc/>
    public Task<SalesKpisDto> Handle(GetSalesKpisQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request.From.Value!.Value, request.To.Value!.Value, cancellationToken);
    }

    private static decimal? Rate(decimal part, decimal whole) =>
        whole > 0 ? DocumentTotalsCalculator.Round(part * 100m / whole) : null;

    private async Task<SalesKpisDto> HandleCoreAsync(DateOnly from, DateOnly to, CancellationToken cancellationToken) =>
        new(
            new SalesKpiPeriodDto(from, to),
            await BacklogAsync(cancellationToken).ConfigureAwait(false),
            await FillRateAsync(from, to, cancellationToken).ConfigureAwait(false),
            await QuoteConversionAsync(from, to, cancellationToken).ConfigureAwait(false),
            new ReturnKpisDto(
                await returns.CountAsync(r => r.Date >= from && r.Date <= to, cancellationToken).ConfigureAwait(false),
                await returns.CountAsync(r => r.Date >= from && r.Date <= to && r.Status == SalesReturnStatus.Credited, cancellationToken).ConfigureAwait(false)));

    private async Task<OrderBacklogDto> BacklogAsync(CancellationToken cancellationToken)
    {
        var open = await orders.ListAsync(o => OpenOrderStatuses.Contains(o.Status), cancellationToken).ConfigureAwait(false);
        var ids = open.Select(o => o.Id).ToList();
        var lines = await orderItems.ListAsync(i => ids.Contains(i.SalesOrderId), cancellationToken).ConfigureAwait(false);
        var openLines = 0;
        var value = 0m;
        foreach (var line in lines)
        {
            var remaining = line.Quantity - line.QuantityDelivered;
            if (remaining <= 0 || line.Quantity <= 0)
            {
                continue;
            }

            openLines++;
            value += line.LineTotal * remaining / line.Quantity;
        }

        return new OrderBacklogDto(open.Count, openLines, DocumentTotalsCalculator.Round(value));
    }

    private async Task<FillRateDto> FillRateAsync(DateOnly from, DateOnly to, CancellationToken cancellationToken)
    {
        var inPeriod = await orders.ListAsync(
            o => o.Date >= from && o.Date <= to && !ExcludedFromFillRate.Contains(o.Status),
            cancellationToken).ConfigureAwait(false);
        var ids = inPeriod.Select(o => o.Id).ToList();
        var lines = await orderItems.ListAsync(i => ids.Contains(i.SalesOrderId), cancellationToken).ConfigureAwait(false);
        var ordered = lines.Sum(l => l.Quantity);
        var delivered = lines.Sum(l => Math.Min(l.QuantityDelivered, l.Quantity));
        var full = lines.Count(l => l.QuantityDelivered >= l.Quantity);
        return new FillRateDto(
            inPeriod.Count,
            lines.Count,
            full,
            Rate(full, lines.Count),
            Math.Round(ordered, 4, MidpointRounding.AwayFromZero),
            Math.Round(delivered, 4, MidpointRounding.AwayFromZero),
            Rate(delivered, ordered));
    }

    private async Task<QuoteConversionDto> QuoteConversionAsync(DateOnly from, DateOnly to, CancellationToken cancellationToken)
    {
        var found = await quotes.ListAsync(
            q => q.Date >= from && q.Date <= to && q.Status != QuoteStatus.Superseded,
            cancellationToken).ConfigureAwait(false);
        var ids = found.Select(q => (Guid?)q.Id).ToList();
        var converted = (await orders.ListAsync(o => ids.Contains(o.QuoteId), cancellationToken).ConfigureAwait(false))
            .Select(o => o.QuoteId)
            .Distinct()
            .Count();
        var accepted = found.Where(q => string.Equals(q.Status, QuoteStatus.Accepted, StringComparison.Ordinal) || string.Equals(q.Status, ConvertedQuoteStatus, StringComparison.Ordinal)).ToList();
        var rejected = found.Count(q => string.Equals(q.Status, QuoteStatus.Rejected, StringComparison.Ordinal));
        var expired = found.Count(q => string.Equals(q.Status, QuoteStatus.Expired, StringComparison.Ordinal));
        var decided = accepted.Count + rejected + expired;
        return new QuoteConversionDto(
            found.Count,
            accepted.Count,
            rejected,
            expired,
            found.Count - decided,
            converted,
            DocumentTotalsCalculator.Round(found.Sum(q => q.TotalNet)),
            DocumentTotalsCalculator.Round(accepted.Sum(q => q.TotalNet)),
            Rate(accepted.Count, decided),
            Rate(converted, found.Count));
    }
}
