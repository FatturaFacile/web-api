// <copyright file="CrmPartnerProgram.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Crm.Partners;

/// <summary>
/// The partner programme: the annual revenue of a partner is the amount of its deals won in the last twelve months (the
/// amount of the opportunity when one is linked); its tier is the highest rank whose minimum revenue is reached.
/// </summary>
/// <param name="deals">The deal registrations.</param>
/// <param name="opportunities">The opportunities.</param>
/// <param name="tiers">The tiers.</param>
/// <param name="clock">The clock.</param>
public sealed class CrmPartnerProgram(
    IRepository<CrmDealRegistration> deals,
    IRepository<CrmOpportunity> opportunities,
    IRepository<CrmPartnerTier> tiers,
    IDateTimeProvider clock)
{
    /// <summary>Recomputes the revenue and tier of a partner; the caller saves.</summary>
    /// <param name="partner">The partner.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>Whether the tier changed.</returns>
    public Task<bool> EvaluateAsync(CrmPartner partner, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(partner);
        return EvaluateCoreAsync(partner, cancellationToken);
    }

    private async Task<bool> EvaluateCoreAsync(CrmPartner partner, CancellationToken cancellationToken)
    {
        var id = partner.Id;
        var since = DateOnly.FromDateTime(clock.UtcNow).AddYears(-1);
        var won = await deals.ListAsync(d => d.PartnerId == id && d.Status == CrmDealStatuses.Won && d.RegisteredOn >= since, cancellationToken).ConfigureAwait(false);
        var linked = won.Where(d => d.OpportunityId is not null).Select(d => d.OpportunityId!.Value).ToList();
        var amounts = (await opportunities.ListAsync(o => linked.Contains(o.Id), cancellationToken).ConfigureAwait(false))
            .ToDictionary(o => o.Id, o => o.Amount);
        var revenue = won.Sum(d => d.OpportunityId is { } key && amounts.TryGetValue(key, out var amount) ? amount : d.ExpectedAmount);
        var reached = (await tiers.ListAsync(t => t.MinAnnualRevenue <= revenue, cancellationToken).ConfigureAwait(false))
            .OrderByDescending(t => t.Rank)
            .FirstOrDefault();
        var changed = reached?.Id != partner.TierId;
        partner.ClosedRevenue = revenue;
        partner.TierId = reached?.Id;
        return changed;
    }
}
