// <copyright file="GetReturnsSummaryQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Returns.CustomerReturns;
using FatturaFacile.Application.Sales.Documents;
using FatturaFacile.Domain.Catalog;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Returns;
using FatturaFacile.Domain.Sales;
using MediatR;

namespace FatturaFacile.Application.Returns.Summary;

/// <summary>
/// Handles <see cref="GetReturnsSummaryQuery"/> (Laravel "ReturnsSummaryService::summarize"): the return rate by product and by
/// reason, the ageing of the open returns and the value refunded. The sums run in memory, as SQLite cannot sum decimals.
/// </summary>
/// <param name="customerReturns">The customer returns.</param>
/// <param name="returnLines">The lines of the customer returns.</param>
/// <param name="warranties">The warranties.</param>
/// <param name="invoices">The invoices.</param>
/// <param name="invoiceItems">The invoice lines.</param>
/// <param name="products">The products.</param>
/// <param name="calendar">The calendar of the company.</param>
public sealed class GetReturnsSummaryQueryHandler(
    IRepository<CustomerReturn> customerReturns,
    IRepository<CustomerReturnLine> returnLines,
    IRepository<Warranty> warranties,
    IRepository<Invoice> invoices,
    IRepository<InvoiceItem> invoiceItems,
    IRepository<CatalogProduct> products,
    ITenantCalendar calendar) : IRequestHandler<GetReturnsSummaryQuery, ReturnsSummaryDto>
{
    private static readonly (string Bucket, int Min, int? Max)[] AgeBuckets = [("0_7", 0, 7), ("8_30", 8, 30), ("31_60", 31, 60), ("over_60", 61, null)];

    /// <inheritdoc/>
    public Task<ReturnsSummaryDto> Handle(GetReturnsSummaryQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static List<ReturnsSummaryAgeingDto> Ageing(IReadOnlyList<CustomerReturn> open, DateOnly today)
    {
        var counts = AgeBuckets.ToDictionary(b => b.Bucket, _ => 0, StringComparer.Ordinal);
        foreach (var row in open)
        {
            var age = Math.Max(0, today.DayNumber - row.RequestedOn.DayNumber);
            var (name, _, _) = AgeBuckets.First(b => age >= b.Min && (b.Max is null || age <= b.Max));
            counts[name]++;
        }

        return [.. AgeBuckets.Select(b => new ReturnsSummaryAgeingDto(b.Bucket, counts[b.Bucket]))];
    }

    private static List<ReturnsSummaryReasonDto> ByReason(IReadOnlyList<CustomerReturn> counted, IReadOnlyList<CustomerReturnLine> lines)
    {
        var quantities = lines.GroupBy(l => l.CustomerReturnId).ToDictionary(g => g.Key, g => g.Sum(l => l.Quantity));
        return
        [
            .. counted
                .Where(r => quantities.ContainsKey(r.Id))
                .GroupBy(r => r.ReasonCode, StringComparer.Ordinal)
                .Select(g => new ReturnsSummaryReasonDto(g.Key, g.Count(), ReturnEligibilityCalculator.Fourth(g.Sum(r => quantities[r.Id]))))
                .OrderByDescending(r => r.Quantity)
                .ThenBy(r => r.ReasonCode, StringComparer.Ordinal),
        ];
    }

    private async Task<ReturnsSummaryDto> HandleCoreAsync(GetReturnsSummaryQuery query, CancellationToken cancellationToken)
    {
        var today = await calendar.TodayAsync(cancellationToken).ConfigureAwait(false);
        var from = GetReturnsSummaryQueryValidator.TryRead(query.From, out var parsedFrom) ? parsedFrom : today.AddYears(-1);
        var to = GetReturnsSummaryQueryValidator.TryRead(query.To, out var parsedTo) ? parsedTo : today;
        var inPeriod = await customerReturns.ListAsync(r => r.RequestedOn >= from && r.RequestedOn <= to, cancellationToken).ConfigureAwait(false);
        var counted = inPeriod.Where(r => !string.Equals(r.Status, CustomerReturnStatuses.Rejected, StringComparison.Ordinal)).ToList();
        var openStatuses = CustomerReturnStatuses.Open.ToList();
        var open = await customerReturns.ListAsync(r => openStatuses.Contains(r.Status), cancellationToken).ConfigureAwait(false);
        var activeWarranties = await warranties.CountAsync(w => w.Status == WarrantyStatuses.Active && w.EndsOn >= today, cancellationToken).ConfigureAwait(false);

        List<Guid> countedIds = [.. counted.Select(r => r.Id)];
        var lines = countedIds.Count == 0
            ? []
            : await returnLines.ListAsync(l => countedIds.Contains(l.CustomerReturnId), cancellationToken).ConfigureAwait(false);
        var refunded = inPeriod
            .Where(r => string.Equals(r.Status, CustomerReturnStatuses.Resolved, StringComparison.Ordinal) || string.Equals(r.Status, CustomerReturnStatuses.Closed, StringComparison.Ordinal))
            .Sum(r => r.NetRefundableAmount);

        var totals = new ReturnsSummaryTotalsDto(counted.Count, open.Count, ReturnEligibilityCalculator.Cents(refunded), 0, activeWarranties, 0, 0m);
        var byStatus = CustomerReturnStatuses.All.ToDictionary(s => s, s => inPeriod.Count(r => string.Equals(r.Status, s, StringComparison.Ordinal)), StringComparer.Ordinal);
        return new ReturnsSummaryDto(
            new ReturnsSummaryPeriodDto(from, to),
            totals,
            ByReason(counted, lines),
            await ByProductAsync(lines, from, to, cancellationToken).ConfigureAwait(false),
            Ageing(open, today),
            byStatus);
    }

    private async Task<List<ReturnsSummaryProductDto>> ByProductAsync(IReadOnlyList<CustomerReturnLine> lines, DateOnly from, DateOnly to, CancellationToken cancellationToken)
    {
        if (lines.Count == 0)
        {
            return [];
        }

        var returned = lines.GroupBy(l => l.ProductId).ToDictionary(g => g.Key, g => g.Sum(l => l.Quantity));
        var productIds = returned.Keys.ToList();
        var sold = await invoices.ListAsync(
            i => i.Date >= from && i.Date <= to && i.InvoiceType != InvoiceTypes.CreditNote && i.InvoiceType != InvoiceTypes.Proforma,
            cancellationToken).ConfigureAwait(false);
        var invoiceIds = sold.Select(i => i.Id).ToList();
        var items = invoiceIds.Count == 0
            ? []
            : await invoiceItems.ListAsync(i => invoiceIds.Contains(i.InvoiceId) && i.ProductId != null && productIds.Contains(i.ProductId.Value), cancellationToken).ConfigureAwait(false);
        var soldByProduct = items.GroupBy(i => i.ProductId!.Value).ToDictionary(g => g.Key, g => g.Sum(i => i.Quantity));
        var names = (await products.ListAsync(p => productIds.Contains(p.Id), cancellationToken).ConfigureAwait(false)).ToDictionary(p => p.Id);
        return
        [
            .. returned
                .Select(pair =>
                {
                    var soldQuantity = soldByProduct.GetValueOrDefault(pair.Key);
                    _ = names.TryGetValue(pair.Key, out var product);
                    decimal? rate = soldQuantity > 0 ? ReturnEligibilityCalculator.Cents(pair.Value / soldQuantity * 100m) : null;
                    return new ReturnsSummaryProductDto(pair.Key, product?.Sku, product?.Name, ReturnEligibilityCalculator.Fourth(pair.Value), ReturnEligibilityCalculator.Fourth(soldQuantity), rate);
                })
                .OrderByDescending(p => p.ReturnedQuantity)
                .ThenBy(p => p.ProductId),
        ];
    }
}
