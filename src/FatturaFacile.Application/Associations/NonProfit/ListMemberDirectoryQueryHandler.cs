// <copyright file="ListMemberDirectoryQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Associations.Common;
using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.Associations;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Associations.NonProfit;

/// <summary>Handles <see cref="ListMemberDirectoryQuery"/>.</summary>
/// <remarks>The voting right and the dues are derived, so those two filters select the people before the page is cut.</remarks>
/// <param name="gate">The capability gate.</param>
/// <param name="members">The people.</param>
/// <param name="contacts">The contacts.</param>
/// <param name="memberships">The memberships.</param>
/// <param name="types">The membership categories.</param>
/// <param name="families">The households.</param>
/// <param name="standings">The state of the dues.</param>
/// <param name="executor">The query executor.</param>
/// <param name="grid">The grid engine.</param>
[System.Diagnostics.CodeAnalysis.SuppressMessage("Major Code Smell", "S107:Methods should not have too many parameters", Justification = "The collaborators of one read model, injected.")]
public sealed class ListMemberDirectoryQueryHandler(
    AssociationCapabilityGate gate,
    IRepository<AssociationMember> members,
    IRepository<Contact> contacts,
    IRepository<AssociationMembership> memberships,
    IRepository<AssociationMembershipType> types,
    IRepository<AssociationFamily> families,
    AssociationFeeStandingService standings,
    IQueryExecutor executor,
    IGridQuery grid)
    : IRequestHandler<ListMemberDirectoryQuery, GridResult<MemberDirectoryEntryDto>>
{
    private static readonly GridColumnMap<AssociationMember> Columns = new GridColumnMap<AssociationMember>()
        .Add("status", x => x.Status)
        .Add("joined_on", x => x.JoinedOn)
        .Add("family_id", x => x.FamilyId)
        .Add("created_at", x => x.CreatedAt);

    /// <inheritdoc/>
    public Task<GridResult<MemberDirectoryEntryDto>> Handle(ListMemberDirectoryQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static bool Matches(MemberDirectoryEntryDto entry, MemberDirectoryFilter filter) =>
        (filter.VotingRights is not { } votes || entry.VotingRights == votes)
        && (string.IsNullOrWhiteSpace(filter.Dues) || string.Equals(entry.Dues, filter.Dues, StringComparison.Ordinal));

    private static AssociationMembership? Current(IEnumerable<AssociationMembership> held)
    {
        var latest = held.OrderByDescending(m => m.ValidTo).ThenByDescending(m => m.Id).ToList();
        return latest.Find(m => string.Equals(m.Status, AssociationMembership.ActiveStatus, StringComparison.Ordinal)) ?? latest.FirstOrDefault();
    }

    private static bool Votes(AssociationMember member, AssociationMembership? membership, IReadOnlyDictionary<Guid, AssociationMembershipType> categories) =>
        member.VotingRights
        ?? (membership is not null && categories.TryGetValue(membership.MembershipTypeId, out var type) && type.HasVotingRights);

    private async Task<GridResult<MemberDirectoryEntryDto>> HandleCoreAsync(ListMemberDirectoryQuery request, CancellationToken cancellationToken)
    {
        await gate.RequireReadAsync(cancellationToken).ConfigureAwait(false);
        var source = Filtered(request.Filter);
        if (request.Filter.VotingRights is not null || !string.IsNullOrWhiteSpace(request.Filter.Dues))
        {
            var candidates = await executor.ToListAsync(source, cancellationToken).ConfigureAwait(false);
            var kept = (await DescribeAsync(candidates, cancellationToken).ConfigureAwait(false))
                .Where(e => Matches(e, request.Filter))
                .Select(e => e.Id)
                .ToList();
            source = source.Where(m => kept.Contains(m.Id));
        }

        var result = await grid.ExecuteAsync(source.OrderBy(m => m.Id), Columns, request.Grid, page => page, cancellationToken).ConfigureAwait(false);
        var rows = (await DescribeAsync([.. result.Page?.Items ?? []], cancellationToken).ConfigureAwait(false)).ToDictionary(e => e.Id);
        return result.Map(m => rows[m.Id]);
    }

    private IQueryable<AssociationMember> Filtered(MemberDirectoryFilter filter)
    {
        var source = members.Query();
        if (!string.IsNullOrWhiteSpace(filter.Status))
        {
            source = source.Where(m => m.Status == filter.Status);
        }

        if (filter.FamilyId is { } familyId)
        {
            source = source.Where(m => m.FamilyId == familyId);
        }

        if (filter.MembershipTypeId is { } typeId)
        {
            var active = memberships.Query().Where(x => x.MembershipTypeId == typeId && x.Status == AssociationMembership.ActiveStatus);
            source = source.Where(m => active.Any(x => x.MemberId == m.Id));
        }

        if (!string.IsNullOrWhiteSpace(filter.Search))
        {
#pragma warning disable CA1304, CA1311, CA1862, MA0011, S1067, S1449 // Translated to SQL LOWER by the provider.
            var term = filter.Search.Trim().ToLower();
            var found = contacts.Query().Where(c =>
                (c.FirstName != null && c.FirstName.ToLower().Contains(term))
                || (c.LastName != null && c.LastName.ToLower().Contains(term))
                || (c.CompanyName != null && c.CompanyName.ToLower().Contains(term))
                || (c.Email != null && c.Email.ToLower().Contains(term)));
#pragma warning restore CA1304, CA1311, CA1862, MA0011, S1067, S1449
            source = source.Where(m => found.Any(c => c.Id == m.ContactId));
        }

        return source;
    }

    private async Task<IReadOnlyList<MemberDirectoryEntryDto>> DescribeAsync(IReadOnlyList<AssociationMember> people, CancellationToken cancellationToken)
    {
        if (people.Count == 0)
        {
            return [];
        }

        var ids = people.Select(m => m.Id).ToList();
        var contactIds = people.Select(m => m.ContactId).Distinct().ToList();
        var familyIds = people.Where(m => m.FamilyId != null).Select(m => m.FamilyId!.Value).Distinct().ToList();
        var cards = (await contacts.ListAsync(c => contactIds.Contains(c.Id), cancellationToken).ConfigureAwait(false)).ToDictionary(c => c.Id);
        var held = (await memberships.ListAsync(x => ids.Contains(x.MemberId), cancellationToken).ConfigureAwait(false)).ToLookup(x => x.MemberId);
        var categories = (await types.ListAsync(predicate: null, cancellationToken).ConfigureAwait(false)).ToDictionary(t => t.Id);
        var households = (await families.ListAsync(f => familyIds.Contains(f.Id), cancellationToken).ConfigureAwait(false)).ToDictionary(f => f.Id);
        var dues = await standings.GetStandingsAsync(ids, cancellationToken).ConfigureAwait(false);
        return
        [
            .. people.Select(m =>
            {
                var card = cards.GetValueOrDefault(m.ContactId);
                var membership = Current(held[m.Id]);
                var family = m.FamilyId is { } familyId ? households.GetValueOrDefault(familyId) : null;
                return new MemberDirectoryEntryDto(
                    m.Id,
                    membership?.CardNumber,
                    card?.DisplayName ?? string.Empty,
                    card?.Email,
                    m.Status,
                    membership is null ? null : categories.GetValueOrDefault(membership.MembershipTypeId)?.Name,
                    membership?.MembershipTypeId,
                    family is null ? null : new MemberDirectoryHouseholdDto(family.Id, family.Name, m.IsHouseholdHead),
                    Votes(m, membership, categories),
                    m.JoinedOn,
                    dues[m.Id]);
            }),
        ];
    }
}
