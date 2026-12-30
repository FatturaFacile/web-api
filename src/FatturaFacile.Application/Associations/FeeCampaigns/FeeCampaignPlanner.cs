// <copyright file="FeeCampaignPlanner.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Associations.Common;
using FatturaFacile.Domain.Associations;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Associations.FeeCampaigns;

/// <summary>Decides who a fee campaign charges and how much.</summary>
/// <param name="memberships">The memberships.</param>
/// <param name="types">The membership types.</param>
/// <param name="plans">The fee plans.</param>
/// <param name="members">The members.</param>
/// <param name="names">The names.</param>
/// <param name="fees">The fee assigner.</param>
public sealed class FeeCampaignPlanner(
    IRepository<AssociationMembership> memberships,
    IRepository<AssociationMembershipType> types,
    IRepository<AssociationFeePlan> plans,
    IRepository<AssociationMember> members,
    FeeCampaignMemberNames names,
    AssociationFeeAssigner fees)
{
    private const string HonoraryCode = "HONORARY";

    /// <summary>
    /// The active members with an active membership in the year, one row each (the latest membership), families together
    /// and in the order they joined.
    /// </summary>
    /// <param name="year">The year.</param>
    /// <param name="membershipTypeIds">The types to limit to; every type when empty.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The candidates.</returns>
    public async Task<IReadOnlyList<FeeCampaignCandidate>> CandidatesAsync(int year, IReadOnlyList<Guid>? membershipTypeIds, CancellationToken cancellationToken)
    {
        var first = new DateOnly(year, 1, 1);
        var last = new DateOnly(year, 12, 31);
        var current = await memberships.ListAsync(
            m => m.Status == AssociationMembership.ActiveStatus && m.ValidFrom <= last && m.ValidTo >= first,
            cancellationToken).ConfigureAwait(false);
        if (membershipTypeIds is { Count: > 0 })
        {
            current = [.. current.Where(m => membershipTypeIds.Contains(m.MembershipTypeId))];
        }

        var memberIds = current.Select(m => m.MemberId).Distinct().ToList();
        var people = (await members.ListAsync(m => memberIds.Contains(m.Id) && m.Status == "active", cancellationToken).ConfigureAwait(false))
            .ToDictionary(m => m.Id);
        var kinds = (await types.ListAsync(_ => true, cancellationToken).ConfigureAwait(false)).ToDictionary(t => t.Id);
        var prices = (await plans.ListAsync(_ => true, cancellationToken).ConfigureAwait(false)).ToDictionary(p => p.Id);

        return
        [
            .. current
                .Where(m => people.ContainsKey(m.MemberId) && kinds.ContainsKey(m.MembershipTypeId))
                .GroupBy(m => m.MemberId)
                .Select(g => g.OrderByDescending(m => m.ValidFrom).ThenByDescending(m => m.Id).First())
                .Select(m =>
                {
                    var type = kinds[m.MembershipTypeId];
                    var plan = type.FeePlanId is { } planId ? prices.GetValueOrDefault(planId) : null;
                    return new FeeCampaignCandidate(people[m.MemberId], m, type, plan);
                })
                .OrderBy(c => c.Member.FamilyId is null)
                .ThenBy(c => c.Member.FamilyId)
                .ThenBy(c => c.Member.JoinedOn)
                .ThenBy(c => c.Member.Id),
        ];
    }

    /// <summary>What every candidate would be charged.</summary>
    /// <param name="year">The year.</param>
    /// <param name="dueOn">The due day.</param>
    /// <param name="membershipTypeIds">The types to limit to.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The rows.</returns>
    public async Task<IReadOnlyList<FeeCampaignPreviewRowDto>> RowsAsync(int year, DateOnly dueOn, IReadOnlyList<Guid>? membershipTypeIds, CancellationToken cancellationToken)
    {
        var candidates = await CandidatesAsync(year, membershipTypeIds, cancellationToken).ConfigureAwait(false);
        var cards = await names.ByMemberAsync([.. candidates.Select(c => c.Member)], cancellationToken).ConfigureAwait(false);
        var endsOn = dueOn.AddYears(1).AddDays(-1);
        var chargedInFamily = new Dictionary<Guid, int>();
        List<FeeCampaignPreviewRowDto> rows = [];

        foreach (var (member, membership, type, plan) in candidates)
        {
            var waive = WaiveReason(type, plan);
            var row = new FeeCampaignPreviewRowDto(
                member.Id,
                membership.Id,
                cards.GetValueOrDefault(member.Id)?.DisplayName ?? string.Empty,
                type.Id,
                type.Name,
                plan?.Id,
                member.FamilyId,
                Position: null,
                BaseAmount: 0m,
                DiscountPercentage: 0m,
                DiscountAmount: 0m,
                FinalAmount: 0m,
                waive is null ? AssociationFeeCampaignItem.PendingStatus : AssociationFeeCampaignItem.WaivedStatus,
                waive);

            if (waive is null)
            {
                var extra = member.FamilyId is { } family ? chargedInFamily.GetValueOrDefault(family) : 0;
                var quote = await fees.QuoteAsync(member, plan!, dueOn, endsOn, extra, cancellationToken).ConfigureAwait(false);
                if (member.FamilyId is { } familyId)
                {
                    chargedInFamily[familyId] = extra + 1;
                }

                row = row with
                {
                    Position = extra + 1,
                    BaseAmount = quote.Gross,
                    DiscountPercentage = quote.Gross == 0m ? 0m : Math.Round(quote.Discount / quote.Gross * 100m, 2, MidpointRounding.AwayFromZero),
                    DiscountAmount = quote.Discount,
                    FinalAmount = quote.Net,
                };
            }

            rows.Add(row);
        }

        return rows;
    }

    private static string? WaiveReason(AssociationMembershipType type, AssociationFeePlan? plan)
    {
        var free = plan is null || plan.Amount <= 0m ? "no_fee" : null;
        return string.Equals(type.Code, HonoraryCode, StringComparison.OrdinalIgnoreCase) ? "honorary" : free;
    }
}
