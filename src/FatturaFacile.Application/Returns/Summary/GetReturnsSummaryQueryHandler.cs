// <copyright file="GetReturnsSummaryQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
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
/// reason, the ageing of the open returns and the value refunded, over the return authorisations and the customer returns, with the open warranty claims and the returns to the supplier. The sums
/// run in memory, as SQLite cannot sum decimals.
/// </summary>
/// <param name="customerReturns">The customer returns.</param>
/// <param name="returnLines">The lines of the customer returns.</param>
/// <param name="rmas">The return authorisations.</param>
/// <param name="rmaLines">The lines of the return authorisations.</param>
/// <param name="warranties">The warranties.</param>
/// <param name="claims">The warranty claims.</param>
/// <param name="supplierReturns">The returns to the supplier.</param>
/// <param name="invoices">The invoices.</param>
/// <param name="invoiceItems">The invoice lines.</param>
/// <param name="products">The products.</param>
/// <param name="calendar">The calendar of the company.</param>
[SuppressMessage("Major Code Smell", "S107:Methods should not have too many parameters", Justification = "The dashboard reads the returns, their lines, the warranties, the sales and the products.")]
public sealed class GetReturnsSummaryQueryHandler(
    IRepository<CustomerReturn> customerReturns,
    IRepository<CustomerReturnLine> returnLines,
    IRepository<Rma> rmas,
    IRepository<RmaLine> rmaLines,
    IRepository<Warranty> warranties,
    IRepository<WarrantyClaim> claims,
    IRepository<SupplierReturn> supplierReturns,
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

    private static List<ReturnsSummaryAgeingDto> Ageing(IReadOnlyList<DateOnly> open, DateOnly today)
    {
        var counts = AgeBuckets.ToDictionary(b => b.Bucket, _ => 0, StringComparer.Ordinal);
        foreach (var requestedOn in open)
        {
            var age = Math.Max(0, today.DayNumber - requestedOn.DayNumber);
            var (name, _, _) = AgeBuckets.First(b => age >= b.Min && (b.Max is null || age <= b.Max));
            counts[name]++;
        }

        return [.. AgeBuckets.Select(b => new ReturnsSummaryAgeingDto(b.Bucket, counts[b.Bucket]))];
    }

    private static List<ReturnsSummaryReasonDto> ByReason(IReadOnlyList<(Guid Id, string Reason)> counted, IReadOnlyList<(Guid ReturnId, Guid ProductId, decimal Quantity)> lines)
    {
        var quantities = lines.GroupBy(l => l.ReturnId).ToDictionary(g => g.Key, g => g.Sum(l => l.Quantity));
        return
        [
            .. counted
                .Where(r => quantities.ContainsKey(r.Id))
                .GroupBy(r => r.Reason, StringComparer.Ordinal)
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
        var customerInPeriod = await customerReturns.ListAsync(r => r.RequestedOn >= from && r.RequestedOn <= to, cancellationToken).ConfigureAwait(false);
        var rmaInPeriod = await rmas.ListAsync(r => r.RequestedOn >= from && r.RequestedOn <= to, cancellationToken).ConfigureAwait(false);
        var customerCounted = customerInPeriod.Where(r => !string.Equals(r.Status, CustomerReturnStatuses.Rejected, StringComparison.Ordinal)).ToList();
        var rmaCounted = rmaInPeriod.Where(r => RmaStatuses.Counting.Contains(r.Status, StringComparer.Ordinal)).ToList();
        string[] openStatuses = [.. CustomerReturnStatuses.Open];
        var customerOpen = await customerReturns.ListAsync(r => openStatuses.Contains(r.Status), cancellationToken).ConfigureAwait(false);
        var rmaOpen = await rmas.ListAsync(r => openStatuses.Contains(r.Status), cancellationToken).ConfigureAwait(false);
        var activeWarranties = await warranties.CountAsync(w => w.Status == WarrantyStatuses.Active && w.EndsOn >= today, cancellationToken).ConfigureAwait(false);
        var openClaims = await claims.CountAsync(c => c.Status == WarrantyClaimStatuses.Open, cancellationToken).ConfigureAwait(false);
        string[] openSupplierStatuses = [.. SupplierReturnStatuses.Open];
        string[] expectingStatuses = [.. SupplierReturnStatuses.Expecting];
        var openSupplierReturns = await supplierReturns.CountAsync(r => openSupplierStatuses.Contains(r.Status), cancellationToken).ConfigureAwait(false);
        var expectedCredit = (await supplierReturns.ListAsync(r => expectingStatuses.Contains(r.Status), cancellationToken).ConfigureAwait(false)).Sum(r => r.CreditExpected);

        List<Guid> customerIds = [.. customerCounted.Select(r => r.Id)];
        List<Guid> rmaIds = [.. rmaCounted.Select(r => r.Id)];
        var customerLineRows = customerIds.Count == 0
            ? []
            : await returnLines.ListAsync(l => customerIds.Contains(l.CustomerReturnId), cancellationToken).ConfigureAwait(false);
        var rmaLineRows = rmaIds.Count == 0
            ? []
            : await rmaLines.ListAsync(l => rmaIds.Contains(l.RmaId), cancellationToken).ConfigureAwait(false);
        List<(Guid ReturnId, Guid ProductId, decimal Quantity)> lines =
        [
            .. customerLineRows.Select(l => (l.CustomerReturnId, l.ProductId, l.Quantity)),
            .. rmaLineRows.Select(l => (l.RmaId, l.ProductId, l.Quantity)),
        ];
        List<(Guid Id, string Reason)> counted =
        [
            .. customerCounted.Select(r => (r.Id, r.ReasonCode)),
            .. rmaCounted.Select(r => (r.Id, r.ReasonCode)),
        ];
        var refunded = customerInPeriod
            .Where(r => string.Equals(r.Status, CustomerReturnStatuses.Resolved, StringComparison.Ordinal) || string.Equals(r.Status, CustomerReturnStatuses.Closed, StringComparison.Ordinal))
            .Sum(r => r.NetRefundableAmount)
            + rmaInPeriod
                .Where(r => string.Equals(r.Status, RmaStatuses.Resolved, StringComparison.Ordinal) || string.Equals(r.Status, RmaStatuses.Closed, StringComparison.Ordinal))
                .Sum(r => r.RefundAmount ?? 0m);

        var totals = new ReturnsSummaryTotalsDto(
            customerCounted.Count + rmaInPeriod.Count,
            customerOpen.Count + rmaOpen.Count,
            ReturnEligibilityCalculator.Cents(refunded),
            openClaims,
            activeWarranties,
            openSupplierReturns,
            ReturnEligibilityCalculator.Cents(expectedCredit));
        var byStatus = CustomerReturnStatuses.All.ToDictionary(
            s => s,
            s => customerInPeriod.Count(r => string.Equals(r.Status, s, StringComparison.Ordinal)) + rmaInPeriod.Count(r => string.Equals(r.Status, s, StringComparison.Ordinal)),
            StringComparer.Ordinal);
        return new ReturnsSummaryDto(
            new ReturnsSummaryPeriodDto(from, to),
            totals,
            ByReason(counted, lines),
            await ByProductAsync(lines, from, to, cancellationToken).ConfigureAwait(false),
            Ageing([.. customerOpen.Select(r => r.RequestedOn), .. rmaOpen.Select(r => r.RequestedOn)], today),
            byStatus);
    }

    private async Task<List<ReturnsSummaryProductDto>> ByProductAsync(IReadOnlyList<(Guid ReturnId, Guid ProductId, decimal Quantity)> lines, DateOnly from, DateOnly to, CancellationToken cancellationToken)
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
