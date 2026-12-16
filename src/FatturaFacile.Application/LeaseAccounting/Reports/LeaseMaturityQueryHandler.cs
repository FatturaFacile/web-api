// <copyright file="LeaseMaturityQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.LeaseAccounting.Common;
using FatturaFacile.Application.LeaseAccounting.Measurement;
using FatturaFacile.Application.Sales.Documents;
using FatturaFacile.Domain.LeaseAccounting;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.LeaseAccounting.Reports;

/// <summary>Handles <see cref="LeaseMaturityQuery"/>.</summary>
/// <param name="contracts">The leases.</param>
/// <param name="lines">The schedule rows.</param>
/// <param name="calendar">The calendar of the company.</param>
public sealed class LeaseMaturityQueryHandler(IRepository<LeaseContract> contracts, IRepository<LeaseScheduleLine> lines, ITenantCalendar calendar)
    : IRequestHandler<LeaseMaturityQuery, LeaseMaturityReportDto>
{
    /// <inheritdoc/>
    public Task<LeaseMaturityReportDto> Handle(LeaseMaturityQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static LeaseMaturitySectionDto Section(string currency, IReadOnlyList<LeaseContract> leases, ILookup<Guid, LeaseScheduleLine> schedules, DateOnly asOf)
    {
        var measured = leases.Where(c => !LeaseMeasurer.IsExempt(c)).Select(c => LeaseMaturityCalculator.Row(c, [.. schedules[c.Id]], asOf)).ToList();
        var exempt = leases.Where(LeaseMeasurer.IsExempt).SelectMany(c => LeaseMaturityCalculator.ExemptPayments(c, asOf));
        var (first, second, third) = LeaseMaturityCalculator.Buckets(exempt, asOf);
        var commitments = new LeaseBucketsDto(LeaseMoney.Text(first), LeaseMoney.Text(second), LeaseMoney.Text(third));
        return new LeaseMaturitySectionDto(currency, measured, LeaseMaturityCalculator.Totals(measured), commitments);
    }

    private async Task<LeaseMaturityReportDto> HandleCoreAsync(LeaseMaturityQuery request, CancellationToken cancellationToken)
    {
        var asOf = request.AsOf is { } text
            ? DateOnly.ParseExact(text, "yyyy-MM-dd", CultureInfo.InvariantCulture)
            : await calendar.TodayAsync(cancellationToken).ConfigureAwait(false);
        var found = await contracts.ListAsync(c => c.Status == LeaseCatalog.Active && c.CommencementDate <= asOf, cancellationToken).ConfigureAwait(false);
        var selected = found
            .Where(c => request.Currency is null || string.Equals(c.Currency, request.Currency, StringComparison.Ordinal))
            .OrderBy(c => c.Number, StringComparer.Ordinal)
            .ToList();
        var ids = selected.ConvertAll(c => c.Id);
        var rows = await lines.ListAsync(l => ids.Contains(l.LeaseContractId) && l.Status != LeaseCatalog.Superseded, cancellationToken).ConfigureAwait(false);
        var schedules = rows.OrderBy(l => l.PeriodNumber).ToLookup(l => l.LeaseContractId);
        var sections = selected
            .GroupBy(c => c.Currency, StringComparer.Ordinal)
            .OrderBy(g => g.Key, StringComparer.Ordinal)
            .Select(g => Section(g.Key, [.. g], schedules, asOf))
            .ToList();
        return new LeaseMaturityReportDto(asOf, sections);
    }
}
