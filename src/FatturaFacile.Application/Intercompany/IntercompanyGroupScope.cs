// <copyright file="IntercompanyGroupScope.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.Consolidation;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Intercompany;

/// <summary>
/// Reads a consolidation group of the active tenant and checks that the user can reach every entity in it.
/// </summary>
/// <param name="groups">The groups.</param>
/// <param name="members">The members.</param>
/// <param name="directory">The access check and the names of the entities.</param>
public sealed class IntercompanyGroupScope(
    IRepository<ConsolidationGroup> groups,
    IRepository<ConsolidationMember> members,
    ConsolidationTenantDirectory directory)
{
    /// <summary>Reads a readable group.</summary>
    /// <param name="groupId">The group.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The readable group.</returns>
    /// <exception cref="FatturaFacile.Domain.Exceptions.EntityNotFoundException">When the record is missing.</exception>
    /// <exception cref="FatturaFacile.Domain.Exceptions.ForbiddenAccessException">When an entity of the group is out of reach.</exception>
    public async Task<ConsolidationGroup> GetAsync(Guid groupId, CancellationToken cancellationToken)
    {
        var group = await groups.GetByIdAsync(groupId, cancellationToken).ConfigureAwait(false) ?? throw IntercompanyErrors.Missing();
        foreach (var entity in await EntityIdsAsync(group, cancellationToken).ConfigureAwait(false))
        {
            if (!await directory.IsAccessibleAsync(entity, cancellationToken).ConfigureAwait(false))
            {
                throw IntercompanyErrors.Forbidden();
            }
        }

        return group;
    }

    /// <summary>Lists the entities of a group: the parent and the members.</summary>
    /// <param name="group">The group.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The entities.</returns>
    public Task<IReadOnlyList<Guid>> EntityIdsAsync(ConsolidationGroup group, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(group);
        return EntityIdsCoreAsync(group, cancellationToken);
    }

    /// <summary>Gets the names of the entities.</summary>
    /// <param name="tenantIds">The entities.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The names by identifier.</returns>
    public Task<IReadOnlyDictionary<Guid, string>> NamesAsync(IReadOnlyCollection<Guid> tenantIds, CancellationToken cancellationToken) =>
        directory.NamesAsync(tenantIds, cancellationToken);

    private async Task<IReadOnlyList<Guid>> EntityIdsCoreAsync(ConsolidationGroup group, CancellationToken cancellationToken)
    {
        var rows = await members.ListAsync(m => m.GroupId == group.Id, cancellationToken).ConfigureAwait(false);
        return [.. rows.Select(m => m.MemberTenantId).Prepend(group.TenantId!.Value).Distinct()];
    }
}
