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

    /// <inheritdoc/>
    public async Task<BondedDashboardDto> Handle(GetBondedDashboardQuery request, CancellationToken cancellationToken)
    {
        var all = await authorizations.ListAsync(predicate: null, cancellationToken).ConfigureAwait(false);
        var customs = all.Where(a => !string.Equals(a.RegimeType, BondedWarehouseVocabulary.VatDepot, StringComparison.Ordinal)).ToList();
        var today = DateOnly.FromDateTime(clock.UtcNow);
        var openLots = await lots.CountAsync(l => l.CustomsStatus != BondedWarehouseVocabulary.StatusFullyDischarged, cancellationToken).ConfigureAwait(false);
        var handling = await lots.CountAsync(l => l.CustomsStatus == BondedWarehouseVocabulary.StatusUsualHandling, cancellationToken).ConfigureAwait(false);
        var since = today.AddDays(-AeoScore.WindowDays);
        var recent = await audits.ListAsync(a => a.AuditDate >= since, cancellationToken).ConfigureAwait(false);
        return new BondedDashboardDto(
            new AuthorizationCountsDto(all.Count, all.Count(a => a.IsActive)),
            customs.Where(a => a.IsActive).GroupBy(a => a.Currency, StringComparer.Ordinal).Select(Total).ToList(),
            all.Where(a => a.IsActive && a.ValidTo >= today && a.ValidTo <= today.AddDays(ExpiryWindowDays))
                .Select(a => new ExpiringAuthorizationDto(a.Id, a.AuthorizationCode, a.ValidTo.GetValueOrDefault()))
                .ToList(),
            openLots,
            handling,
            AeoScore.Of(recent),
            customs.OrderBy(a => a.AuthorizationCode, StringComparer.Ordinal)
                .Select(PlafondDtoFactory.From)
                .ToList());
    }

    private static CguCurrencyDto Total(IGrouping<string, CustomsWarehouseAuthorization> group)
    {
        var ceiling = group.Sum(a => a.CguMaxCeilingAmount);
        var utilized = group.Sum(a => a.CguUtilizedAmount);
        var percent = ceiling > 0m ? Math.Round(utilized / ceiling * 100m, 2, MidpointRounding.AwayFromZero) : 0m;
        return new CguCurrencyDto(group.Key, ceiling, utilized, group.Sum(a => a.AvailablePlafond), percent);
    }
}
