// <copyright file="CrmQuotaPresenter.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Crm.Common;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Crm.Forecasting;

/// <summary>Computes the attainment of quotas from the won deals.</summary>
/// <param name="deals">The deals.</param>
/// <param name="accounts">The accounts.</param>
public sealed class CrmQuotaPresenter(IRepository<CrmOpportunity> deals, IRepository<CrmAccount> accounts)
{
    /// <summary>Presents a quota.</summary>
    /// <param name="quota">The quota.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The answer.</returns>
    public Task<CrmQuotaDto> PresentAsync(CrmSalesQuota quota, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(quota);
        return PresentCoreAsync(quota, cancellationToken);
    }

    private async Task<CrmQuotaDto> PresentCoreAsync(CrmSalesQuota quota, CancellationToken cancellationToken)
    {
        var (user, from, to, territory) = (quota.UserId, quota.PeriodStart, quota.PeriodEnd, quota.TerritoryId);
        var won = await deals.ListAsync(
            d => d.OwnerUserId == user && d.Status == CrmOpportunityStatuses.Won && d.ActualCloseDate >= from && d.ActualCloseDate <= to,
            cancellationToken).ConfigureAwait(false);
        if (territory is not null)
        {
            var inside = (await accounts.ListAsync(a => a.TerritoryId == territory, cancellationToken).ConfigureAwait(false)).Select(a => a.Id).ToHashSet();
            won = [.. won.Where(d => inside.Contains(d.AccountId))];
        }

        var achieved = won.Sum(d => d.Amount);
        var attainment = new CrmQuotaAttainmentDto(
            CrmText.Money(quota.TargetAmount),
            CrmText.Money(achieved),
            CrmText.Money(Math.Max(0m, quota.TargetAmount - achieved)),
            CrmForecastMath.Percent(achieved, quota.TargetAmount),
            won.Count);
        return new CrmQuotaDto(quota.Id, quota.UserId, quota.TerritoryId, quota.PeriodStart, quota.PeriodEnd, CrmText.Money(quota.TargetAmount), quota.Currency, quota.Notes, attainment);
    }
}
