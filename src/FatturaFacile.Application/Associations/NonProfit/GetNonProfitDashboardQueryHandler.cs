// <copyright file="GetNonProfitDashboardQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Associations.Common;
using FatturaFacile.Domain.Associations;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Associations.NonProfit;

/// <summary>Handles <see cref="GetNonProfitDashboardQuery"/>.</summary>
/// <param name="gate">The capability gate.</param>
/// <param name="members">The members.</param>
/// <param name="memberships">The memberships.</param>
/// <param name="types">The membership types.</param>
/// <param name="campaigns">The fee campaigns.</param>
/// <param name="donations">The donations.</param>
/// <param name="funds">The funds.</param>
/// <param name="movements">The fund movements.</param>
/// <param name="jurisdiction">The jurisdiction.</param>
/// <param name="timeProvider">The clock.</param>
public sealed class GetNonProfitDashboardQueryHandler(
    AssociationCapabilityGate gate,
    IRepository<AssociationMember> members,
    IRepository<AssociationMembership> memberships,
    IRepository<AssociationMembershipType> types,
    IRepository<AssociationFeeCampaign> campaigns,
    IRepository<AssociationDonation> donations,
    IRepository<AssociationFundProject> funds,
    IRepository<AssociationFundMovement> movements,
    AssociationJurisdiction jurisdiction,
    TimeProvider timeProvider)
    : IRequestHandler<GetNonProfitDashboardQuery, NonProfitDashboardDto>
{
    /// <inheritdoc/>
    public Task<NonProfitDashboardDto> Handle(GetNonProfitDashboardQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<NonProfitDashboardDto> HandleCoreAsync(GetNonProfitDashboardQuery request, CancellationToken cancellationToken)
    {
        await gate.RequireReadAsync(cancellationToken).ConfigureAwait(false);
        var year = request.Year ?? timeProvider.GetUtcNow().Year;
        var first = new DateOnly(year, 1, 1);
        var last = new DateOnly(year, 12, 31);
        var company = await jurisdiction.CompanyAsync(cancellationToken).ConfigureAwait(false);
        var runs = await campaigns.ListAsync(c => c.FiscalYear == year, cancellationToken).ConfigureAwait(false);
        var gifts = await donations.ListAsync(d => d.Status == "recorded" && d.ReceivedOn <= last, cancellationToken).ConfigureAwait(false);
        var thisYear = gifts.Where(d => d.ReceivedOn >= first).ToList();
        return new NonProfitDashboardDto(
            year,
            await jurisdiction.CurrentAsync(cancellationToken).ConfigureAwait(false),
            company.DefaultCurrency,
            await MembersAsync(cancellationToken).ConfigureAwait(false),
            new DashboardDuesDto(runs.Sum(c => c.TotalBilledAmount), runs.Sum(c => c.TotalCollectedAmount), runs.Count),
            await FundsAsync(gifts, last, cancellationToken).ConfigureAwait(false),
            new DashboardDonationsDto(
                thisYear.Where(d => d.IsTaxDeductible && string.Equals(d.Kind, "money", StringComparison.Ordinal)).Sum(d => d.Amount),
                thisYear.Where(d => !d.IsTaxDeductible).Sum(d => d.Amount),
                thisYear.Count));
    }

    private async Task<DashboardMembersDto> MembersAsync(CancellationToken cancellationToken)
    {
        var active = await members.ListAsync(m => m.Status == "active", cancellationToken).ConfigureAwait(false);
        var current = await memberships.ListAsync(m => m.Status == AssociationMembership.ActiveStatus, cancellationToken).ConfigureAwait(false);
        var voting = (await types.ListAsync(t => t.HasVotingRights, cancellationToken).ConfigureAwait(false)).Select(t => t.Id).ToHashSet();
        var people = active.ToDictionary(m => m.Id, m => m.VotingRights);
        var voters = current
            .Where(m => people.TryGetValue(m.MemberId, out var own) && (own ?? voting.Contains(m.MembershipTypeId)))
            .Select(m => m.MemberId)
            .Distinct()
            .Count();
        return new DashboardMembersDto(active.Count, voters);
    }

    private async Task<DashboardFundsDto> FundsAsync(IReadOnlyList<AssociationDonation> gifts, DateOnly until, CancellationToken cancellationToken)
    {
        var ids = (await funds.ListAsync(_ => true, cancellationToken).ConfigureAwait(false)).Select(f => f.Id).ToHashSet();
        var rows = await movements.ListAsync(m => m.MovedOn <= until, cancellationToken).ConfigureAwait(false);
        var money = gifts.Where(d => string.Equals(d.Kind, "money", StringComparison.Ordinal)).ToList();
        var restricted = money.Where(d => d.FundProjectId is { } id && ids.Contains(id)).Sum(d => d.Amount)
            + rows.Where(m => ids.Contains(m.FundProjectId)).Sum(m => string.Equals(m.Direction, "outflow", StringComparison.Ordinal) ? -m.Amount : m.Amount);
        var free = money.Where(d => d.FundProjectId is null).Sum(d => d.Amount);
        return new DashboardFundsDto(restricted, free, restricted + free);
    }
}
