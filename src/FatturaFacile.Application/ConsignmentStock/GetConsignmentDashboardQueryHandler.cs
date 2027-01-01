// <copyright file="GetConsignmentDashboardQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Sales.Documents;
using FatturaFacile.Domain.ConsignmentStock;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.ConsignmentStock;

/// <summary>
/// Handles <see cref="GetConsignmentDashboardQuery"/>.
/// </summary>
/// <param name="lots">The lots.</param>
/// <param name="valuer">The valuer.</param>
/// <param name="views">The views.</param>
/// <param name="documents">The documents.</param>
/// <param name="calendar">The calendar.</param>
public sealed class GetConsignmentDashboardQueryHandler(
    IRepository<ConsignmentLotPosition> lots,
    ConsignmentValuer valuer,
    ConsignmentViews views,
    ConsignmentDocumentGenerator documents,
    ITenantCalendar calendar)
    : IRequestHandler<GetConsignmentDashboardQuery, ConsignmentDashboardDto>
{
    /// <inheritdoc/>
    public Task<ConsignmentDashboardDto> Handle(GetConsignmentDashboardQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static decimal Money(decimal value) => Math.Round(value, 2, MidpointRounding.AwayFromZero);

    private async Task<ConsignmentDashboardDto> HandleCoreAsync(GetConsignmentDashboardQuery request, CancellationToken cancellationToken)
    {
        var open = await valuer.OpenAsync(cancellationToken).ConfigureAwait(false);
        var items = await views.ProductsAsync(open.Select(o => o.Lot.ProductId), cancellationToken).ConfigureAwait(false);
        var partners = await views.PartnersAsync(open.Select(o => o.Agreement.PartnerId), cancellationToken).ConfigureAwait(false);
        var today = await calendar.TodayAsync(cancellationToken).ConfigureAwait(false);
        var valued = open.Select(o => (
            o.Lot,
            o.Agreement,
            Days: ConsignmentRules.DaysRemaining(today, o.Lot.DeadlineDate),
            Value: Money(o.Lot.RemainingQuantity * ConsignmentValuer.UnitValue(o.Lot, items.GetValueOrDefault(o.Lot.ProductId), o.Agreement.Direction)))).ToList();
        var ours = valued.Where(v => ConsignmentRules.IsOutbound(v.Agreement.Direction)).Sum(v => v.Value);
        var theirs = valued.Sum(v => v.Value) - ours;
        var soon = valued.Where(v => v.Days > 0 && v.Days <= ConsignmentRules.AmberDays).ToList();
        var byAgreement = valued
            .GroupBy(v => v.Agreement.Id)
            .Select(g => new ConsignmentDashboardAgreementDto(
                g.Key,
                ConsignmentViews.NameOf(partners.GetValueOrDefault(g.First().Agreement.PartnerId)),
                g.First().Agreement.Direction,
                g.Sum(v => v.Value),
                g.Sum(v => v.Lot.RemainingQuantity),
                g.Min(v => (DateOnly?)v.Lot.DeadlineDate)))
            .ToList();
        var expired = await lots.CountAsync(l => l.Status == ConsignmentVocabulary.LotExpiredInvoiced, cancellationToken).ConfigureAwait(false);
        return new ConsignmentDashboardDto
        {
            Currency = await documents.CurrencyAsync(cancellationToken).ConfigureAwait(false),
            OurStockAtThirdPartiesValue = ours,
            ThirdPartyStockAtOurPremisesValue = theirs,
            BalanceSheetValue = ours,
            InsuranceOnlyValue = theirs,
            ExpiringSoonCount = soon.Count,
            ExpiringSoonValue = soon.Sum(v => v.Value),
            OverdueCount = valued.Count(v => v.Days <= 0),
            AutoInvoicedCount = expired,
            OpenLotsCount = valued.Count,
            ByAgreement = byAgreement,
        };
    }
}
