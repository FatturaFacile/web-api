// <copyright file="GetBondedDashboardQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.BondedWarehouses;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.BondedWarehouses;

/// <summary>
/// Handles <see cref="GetBondedDashboardQuery"/>.
/// </summary>
/// <param name="authorizations">The authorizations.</param>
/// <param name="lots">The lots.</param>
/// <param name="audits">The AEO audits.</param>
/// <param name="clock">The clock.</param>
public sealed class GetBondedDashboardQueryHandler(
    IRepository<CustomsWarehouseAuthorization> authorizations,
    IRepository<BondedMrnLot> lots,
    IRepository<AeoComplianceAudit> audits,
    IDateTimeProvider clock)
    : IRequestHandler<GetBondedDashboardQuery, BondedDashboardDto>
{
    private const int ExpiryWindowDays = 60;

    private const int AuditWindowDays = 90;

    /// <inheritdoc/>
    public async Task<BondedDashboardDto> Handle(GetBondedDashboardQuery request, CancellationToken cancellationToken)
    {
        var all = await authorizations.ListAsync(predicate: null, cancellationToken).ConfigureAwait(false);
        var customs = all.Where(a => !string.Equals(a.RegimeType, BondedWarehouseVocabulary.VatDepot, StringComparison.Ordinal)).ToList();
        var today = DateOnly.FromDateTime(clock.UtcNow);
        var openLots = await lots.CountAsync(l => l.CustomsStatus != BondedWarehouseVocabulary.StatusFullyDischarged, cancellationToken).ConfigureAwait(false);
        var handling = await lots.CountAsync(l => l.CustomsStatus == BondedWarehouseVocabulary.StatusUsualHandling, cancellationToken).ConfigureAwait(false);
        var since = today.AddDays(-AuditWindowDays);
        var recent = await audits.ListAsync(a => a.AuditDate >= since, cancellationToken).ConfigureAwait(false);
        return new BondedDashboardDto(
            new AuthorizationCountsDto(all.Count, all.Count(a => a.IsActive)),
            customs.Where(a => a.IsActive).GroupBy(a => a.Currency, StringComparer.Ordinal).Select(Total).ToList(),
            all.Where(a => a.IsActive && a.ValidTo >= today && a.ValidTo <= today.AddDays(ExpiryWindowDays))
                .Select(a => new ExpiringAuthorizationDto(a.Id, a.AuthorizationCode, a.ValidTo.GetValueOrDefault()))
                .ToList(),
            openLots,
            handling,
            Score(recent),
            customs.OrderBy(a => a.AuthorizationCode, StringComparer.Ordinal)
                .Select(a => new PlafondDto(
                    a.Id,
                    a.AuthorizationCode,
                    a.RegimeType,
                    a.Currency,
                    a.CguGuaranteeReference,
                    a.CguMaxCeilingAmount,
                    a.CguUtilizedAmount,
                    a.AvailablePlafond,
                    a.UtilizationPercent,
                    a.IsActive))
                .ToList());
    }

    private static CguCurrencyDto Total(IGrouping<string, CustomsWarehouseAuthorization> group)
    {
        var ceiling = group.Sum(a => a.CguMaxCeilingAmount);
        var utilized = group.Sum(a => a.CguUtilizedAmount);
        var percent = ceiling > 0m ? Math.Round(utilized / ceiling * 100m, 2, MidpointRounding.AwayFromZero) : 0m;
        return new CguCurrencyDto(group.Key, ceiling, utilized, group.Sum(a => a.AvailablePlafond), percent);
    }

    /// <summary>Matched audits count 1, minor variances 0.5, critical ones 0; 100 when nothing was audited.</summary>
    /// <param name="audits">The recent audits.</param>
    /// <returns>The score in percent.</returns>
    private static decimal Score(IReadOnlyList<AeoComplianceAudit> audits)
    {
        if (audits.Count == 0)
        {
            return 100m;
        }

        var points = audits.Sum(a => a.DiscrepancyStatus switch
        {
            BondedWarehouseVocabulary.DiscrepancyMatched => 1m,
            BondedWarehouseVocabulary.DiscrepancyMinor => 0.5m,
            _ => 0m,
        });
        return Math.Round(points / audits.Count * 100m, 1, MidpointRounding.AwayFromZero);
    }
}
