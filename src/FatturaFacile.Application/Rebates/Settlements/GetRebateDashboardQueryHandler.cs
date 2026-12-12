// <copyright file="GetRebateDashboardQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Rebates.Accruals;
using FatturaFacile.Application.Rebates.Common;
using FatturaFacile.Application.Sales.Documents;
using FatturaFacile.Domain.Rebates;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Rebates.Settlements;

/// <summary>
/// Handles <see cref="GetRebateDashboardQuery"/> (Laravel "RebateDashboardService::summary"): the promotions are counted by state today.
/// </summary>
/// <param name="agreements">The agreements.</param>
/// <param name="accruals">The accruals.</param>
/// <param name="settlements">The settlements.</param>
/// <param name="promotions">The promotions.</param>
/// <param name="calendar">The calendar of the company.</param>
public sealed class GetRebateDashboardQueryHandler(
    IRepository<RebateAgreement> agreements,
    IRepository<RebateAccrual> accruals,
    IRepository<RebateSettlement> settlements,
    IRepository<RebatePromotion> promotions,
    ITenantCalendar calendar) : IRequestHandler<GetRebateDashboardQuery, RebateDashboardDto>
{
    private const int EndingDays = 30;

    /// <inheritdoc/>
    public Task<RebateDashboardDto> Handle(GetRebateDashboardQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(cancellationToken);
    }

    private static RebateDirectionTotalsDto Totals(IEnumerable<(string Direction, decimal Amount)> rows)
    {
        var list = rows.ToList();
        decimal Of(string direction) => RebateTierCalculator.Round(list.Where(r => string.Equals(r.Direction, direction, StringComparison.Ordinal)).Sum(r => r.Amount));
        return new RebateDirectionTotalsDto(Of(RebateDirections.Sales), Of(RebateDirections.Purchase));
    }

    private async Task<RebatePromotionCountsDto> PromotionCountsAsync(DateOnly today, CancellationToken cancellationToken)
    {
        var states = (await promotions.ListAsync(predicate: null, cancellationToken).ConfigureAwait(false)).Select(p => p.StateOn(today)).ToList();
        int Count(string state) => states.Count(s => string.Equals(s, state, StringComparison.Ordinal));
        return new RebatePromotionCountsDto(Count(RebatePromotionStates.Active), Count(RebatePromotionStates.Scheduled), Count(RebatePromotionStates.Expired));
    }

    private async Task<RebateDashboardDto> HandleCoreAsync(CancellationToken cancellationToken)
    {
        var today = await calendar.TodayAsync(cancellationToken).ConfigureAwait(false);
        var all = await agreements.ListAsync(predicate: null, cancellationToken).ConfigureAwait(false);
        var direction = all.ToDictionary(a => a.Id, a => a.Direction);
        var open = await accruals.ListAsync(a => a.Status == RebateAccrualStatuses.Accrued, cancellationToken).ConfigureAwait(false);
        var settled = await settlements.ListAsync(s => s.Status == RebateSettlementStatuses.Settled, cancellationToken).ConfigureAwait(false);
        var limit = today.AddDays(EndingDays);
        IReadOnlyList<RebateEndingAgreementDto> ending =
        [
            .. all.Where(a => string.Equals(a.Status, RebateAgreementStatuses.Active, StringComparison.Ordinal) && a.EndsOn >= today && a.EndsOn <= limit)
                .OrderBy(a => a.EndsOn).ThenBy(a => a.Code, StringComparer.Ordinal)
                .Select(a => new RebateEndingAgreementDto(a.Id, a.Code, a.Name, a.EndsOn)),
        ];
        IReadOnlyDictionary<string, int> byStatus = all.GroupBy(a => a.Status, StringComparer.Ordinal).ToDictionary(g => g.Key, g => g.Count(), StringComparer.Ordinal);
        return new RebateDashboardDto(
            new RebateAgreementCountsDto(all.Count, byStatus),
            Totals(open.Where(a => direction.ContainsKey(a.AgreementId)).Select(a => (direction[a.AgreementId], a.RebateAmount))),
            Totals(settled.Where(s => direction.ContainsKey(s.AgreementId)).Select(s => (direction[s.AgreementId], s.Amount))),
            await PromotionCountsAsync(today, cancellationToken).ConfigureAwait(false),
            ending);
    }
}
