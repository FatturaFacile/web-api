// <copyright file="GetEsterometroDashboardQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Sales.Documents;
using FatturaFacile.Domain.Esterometro;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Esterometro;

/// <summary>Handles <see cref="GetEsterometroDashboardQuery"/> (Laravel "getDashboardSummary").</summary>
/// <param name="invoices">The self-invoices.</param>
/// <param name="calendar">The calendar of the company.</param>
public sealed class GetEsterometroDashboardQueryHandler(IRepository<SelfInvoice> invoices, ITenantCalendar calendar)
    : IRequestHandler<GetEsterometroDashboardQuery, EsterometroDashboardDto>
{
    /// <inheritdoc/>
    public Task<EsterometroDashboardDto> Handle(GetEsterometroDashboardQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(cancellationToken);
    }

    private static decimal Round(decimal amount) => Math.Round(amount, 2, MidpointRounding.AwayFromZero);

    private async Task<EsterometroDashboardDto> HandleCoreAsync(CancellationToken cancellationToken)
    {
        var today = await calendar.TodayAsync(cancellationToken).ConfigureAwait(false);
        var rows = await invoices.ListAsync(i => i.Status != SelfInvoiceStatuses.Cancelled, cancellationToken).ConfigureAwait(false);
        var urgencies = rows.ToDictionary(r => r.Id, r => SelfInvoiceDeadlines.ComputeUrgency(r.SdiStatus, r.TransmissionDeadlineDate, today));
        var counts = new EsterometroCountsDto(
            rows.Count,
            urgencies.Values.Count(u => string.Equals(u, DeadlineUrgencies.Overdue, StringComparison.Ordinal)),
            urgencies.Values.Count(u => string.Equals(u, DeadlineUrgencies.DueSoon, StringComparison.Ordinal)),
            urgencies.Values.Count(u => string.Equals(u, DeadlineUrgencies.Upcoming, StringComparison.Ordinal)),
            urgencies.Values.Count(u => string.Equals(u, DeadlineUrgencies.Transmitted, StringComparison.Ordinal)),
            rows.Count(r => string.Equals(r.SdiStatus, SdiTransmissionStatuses.RejectedNs, StringComparison.Ordinal)),
            rows.Count(r => string.Equals(r.Status, SelfInvoiceStatuses.Draft, StringComparison.Ordinal)),
            rows.Count(r => r.IsVatReconciled));
        var totals = new EsterometroTotalsDto(
            Round(rows.Sum(r => r.TaxableAmountEur)),
            Round(rows.Sum(r => r.VatAmountEur)),
            Round(rows.Sum(r => r.DeductibleVatEur)),
            Round(rows.Sum(r => r.NonDeductibleVatEur)));
        var byType = SelfInvoiceDocumentTypes.All
            .Select(type =>
            {
                var ofType = rows.Where(r => string.Equals(r.DocumentType, type, StringComparison.Ordinal)).ToList();
                return new EsterometroTypeBreakdownDto(
                    type,
                    SelfInvoiceDocumentTypes.Description(type),
                    ofType.Count,
                    Round(ofType.Sum(r => r.TaxableAmountEur)),
                    Round(ofType.Sum(r => r.VatAmountEur)),
                    ofType.Count(r => string.Equals(urgencies[r.Id], DeadlineUrgencies.Overdue, StringComparison.Ordinal)));
            })
            .ToList();
        var next = SelfInvoiceDeadlines.NextMonthlyDeadline(today);
        return new EsterometroDashboardDto(today, next, next.DayNumber - today.DayNumber, counts, totals, byType);
    }
}
