// <copyright file="RevenueComparisonQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Sales.Documents;
using MediatR;

namespace FatturaFacile.Application.Analytics;

/// <summary>Sums issued invoices by month over two years.</summary>
/// <param name="issued">The issued invoices.</param>
/// <param name="calendar">The calendar of the company.</param>
public sealed class RevenueComparisonQueryHandler(IssuedInvoices issued, ITenantCalendar calendar)
    : IRequestHandler<RevenueComparisonQuery, RevenueComparisonDto>
{
    /// <inheritdoc/>
    public Task<RevenueComparisonDto> Handle(RevenueComparisonQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<RevenueComparisonDto> HandleCoreAsync(RevenueComparisonQuery request, CancellationToken cancellationToken)
    {
        var year = AnalyticsRules.ParseYear(request.Year) ?? (await calendar.TodayAsync(cancellationToken).ConfigureAwait(false)).Year;
        var current = new decimal[12];
        var previous = new decimal[12];
        foreach (var (invoice, rate) in await issued.LoadAsync(year, cancellationToken).ConfigureAwait(false))
        {
            var months = invoice.Date.Year == year ? current : previous;
            months[invoice.Date.Month - 1] += IssuedInvoices.SignedAmount(invoice, invoice.TotalNet) * rate;
        }

        return new RevenueComparisonDto(
            year,
            year - 1,
            [.. Enumerable.Range(0, 12).Select(m => new RevenueMonthDto(m + 1, KpiAmounts.Text(current[m]), KpiAmounts.Text(previous[m]), YearOverYear.Change(current[m], previous[m])))],
            new RevenueTotalsDto(KpiAmounts.Text(current.Sum()), KpiAmounts.Text(previous.Sum()), YearOverYear.Change(current.Sum(), previous.Sum())));
    }
}
