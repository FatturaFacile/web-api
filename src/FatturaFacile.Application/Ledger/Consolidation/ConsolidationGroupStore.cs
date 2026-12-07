// <copyright file="ConsolidationGroupStore.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Ledger.Consolidation;

/// <summary>
/// Loads a consolidation group with its members and relations for the handlers that work on one group, and builds the DTOs of the
/// group, its members and its intercompany relations. A missing group (or one of another tenant) is a 404.
/// </summary>
/// <param name="groups">The group repository.</param>
/// <param name="members">The member repository.</param>
/// <param name="relations">The intercompany relation repository.</param>
/// <param name="mappings">The intercompany account mapping repository.</param>
/// <param name="directory">The tenant directory.</param>
public sealed class ConsolidationGroupStore(
    IRepository<ConsolidationGroup> groups,
    IRepository<ConsolidationMember> members,
    IRepository<IntercompanyRelation> relations,
    IRepository<IntercompanyAccountMapping> mappings,
    ConsolidationTenantDirectory directory)
{
    /// <summary>
    /// Loads a group.
    /// </summary>
    /// <param name="id">The group identifier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The group.</returns>
    /// <exception cref="Domain.Exceptions.EntityNotFoundException">The group does not exist.</exception>
    public async Task<ConsolidationGroup> GetAsync(Guid id, CancellationToken cancellationToken) =>
        await groups.GetByIdAsync(id, cancellationToken).ConfigureAwait(false) ?? throw ConsolidationErrors.MissingGroup();

    /// <summary>
    /// Loads the members of a group, the parent first.
    /// </summary>
    /// <param name="groupId">The group.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The members.</returns>
    public async Task<IReadOnlyList<ConsolidationMember>> MembersAsync(Guid groupId, CancellationToken cancellationToken) =>
        [
            .. (await members.ListAsync(m => m.GroupId == groupId, cancellationToken).ConfigureAwait(false))
                .OrderByDescending(m => m.IsParent)
                .ThenBy(m => m.CreatedAt)
                .ThenBy(m => m.MemberTenantId),
        ];

    /// <summary>
    /// Loads a member of a group.
    /// </summary>
    /// <param name="groupId">The group.</param>
    /// <param name="memberId">The membership identifier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The member.</returns>
    /// <exception cref="Domain.Exceptions.EntityNotFoundException">The group has no such member.</exception>
    public async Task<ConsolidationMember> GetMemberAsync(Guid groupId, Guid memberId, CancellationToken cancellationToken) =>
        (await members.ListAsync(m => m.Id == memberId && m.GroupId == groupId, cancellationToken).ConfigureAwait(false)).FirstOrDefault()
            ?? throw ConsolidationErrors.MissingMember();

    /// <summary>
    /// Loads an intercompany relation.
    /// </summary>
    /// <param name="id">The relation identifier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The relation.</returns>
    /// <exception cref="Domain.Exceptions.EntityNotFoundException">The relation does not exist.</exception>
    public async Task<IntercompanyRelation> GetRelationAsync(Guid id, CancellationToken cancellationToken) =>
        await relations.GetByIdAsync(id, cancellationToken).ConfigureAwait(false) ?? throw ConsolidationErrors.MissingRelation();

    /// <summary>
    /// Builds the DTO of a group with its members and, when asked, its intercompany relations with their account mappings.
    /// </summary>
    /// <param name="group">The group.</param>
    /// <param name="withRelations">Whether the relations are included.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The DTO.</returns>
    public Task<ConsolidationGroupDto> PresentAsync(ConsolidationGroup group, bool withRelations, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(group);
        return PresentCoreAsync(group, withRelations, cancellationToken);
    }

    /// <summary>
    /// Builds the DTOs of several groups, each with its members.
    /// </summary>
    /// <param name="rows">The groups.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The DTOs, in the order of the groups.</returns>
    public Task<IReadOnlyList<ConsolidationGroupDto>> PresentManyAsync(IReadOnlyList<ConsolidationGroup> rows, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(rows);
        return PresentManyCoreAsync(rows, cancellationToken);
    }

    /// <summary>
    /// Builds the DTO of an intercompany relation with its account mappings.
    /// </summary>
    /// <param name="relation">The relation.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The DTO.</returns>
    public Task<IntercompanyRelationDto> PresentRelationAsync(IntercompanyRelation relation, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(relation);
        return PresentRelationCoreAsync(relation, cancellationToken);
    }

    private static string? NameOf(IReadOnlyDictionary<Guid, string> names, Guid tenantId) =>
        names.TryGetValue(tenantId, out var name) ? name : null;

    private async Task<ConsolidationGroupDto> PresentCoreAsync(ConsolidationGroup group, bool withRelations, CancellationToken cancellationToken)
    {
        var rows = await MembersAsync(group.Id, cancellationToken).ConfigureAwait(false);
        var names = await directory.NamesAsync([.. rows.Select(m => m.MemberTenantId)], cancellationToken).ConfigureAwait(false);
        var memberDtos = rows.Select(m => ConsolidationMemberDto.From(m, NameOf(names, m.MemberTenantId))).ToList();
        return ConsolidationGroupDto.From(group, memberDtos, withRelations ? await RelationsAsync(group.Id, cancellationToken).ConfigureAwait(false) : null);
    }

    private async Task<IReadOnlyList<ConsolidationGroupDto>> PresentManyCoreAsync(IReadOnlyList<ConsolidationGroup> rows, CancellationToken cancellationToken)
    {
        var ids = rows.Select(g => g.Id).ToList();
        var all = await members.ListAsync(m => ids.Contains(m.GroupId), cancellationToken).ConfigureAwait(false);
        var names = await directory.NamesAsync([.. all.Select(m => m.MemberTenantId).Distinct()], cancellationToken).ConfigureAwait(false);
        var result = new List<ConsolidationGroupDto>(rows.Count);
        foreach (var group in rows)
        {
            var own = all.Where(m => m.GroupId == group.Id).OrderByDescending(m => m.IsParent).ThenBy(m => m.CreatedAt).ThenBy(m => m.MemberTenantId);
            result.Add(ConsolidationGroupDto.From(group, [.. own.Select(m => ConsolidationMemberDto.From(m, NameOf(names, m.MemberTenantId)))], relations: null));
        }

        return result;
    }

    private async Task<IntercompanyRelationDto> PresentRelationCoreAsync(IntercompanyRelation relation, CancellationToken cancellationToken) =>
        IntercompanyRelationDto.From(relation, await MappingsOfAsync(relation.Id, cancellationToken).ConfigureAwait(false));

    private async Task<IReadOnlyList<IntercompanyAccountMapping>> MappingsOfAsync(Guid relationId, CancellationToken cancellationToken) =>
        [
            .. (await mappings.ListAsync(m => m.RelationId == relationId, cancellationToken).ConfigureAwait(false))
                .OrderBy(m => m.CreatedAt)
                .ThenBy(m => m.MappingType, StringComparer.Ordinal),
        ];

    private async Task<IReadOnlyList<IntercompanyRelationDto>> RelationsAsync(Guid groupId, CancellationToken cancellationToken)
    {
        var rows = (await relations.ListAsync(r => r.GroupId == groupId, cancellationToken).ConfigureAwait(false)).OrderBy(r => r.CreatedAt).ToList();
        var result = new List<IntercompanyRelationDto>(rows.Count);
        foreach (var relation in rows)
        {
            result.Add(IntercompanyRelationDto.From(relation, await MappingsOfAsync(relation.Id, cancellationToken).ConfigureAwait(false)));
        }

        return result;
    }
}
