// <copyright file="ConsolidationRelationEraser.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Ledger.Consolidation;

/// <summary>
/// Removes intercompany relations together with their account mappings: the soft delete of a relation does not cascade like the foreign
/// key of the Laravel table does.
/// </summary>
/// <param name="relations">The relation repository.</param>
/// <param name="mappings">The account mapping repository.</param>
public sealed class ConsolidationRelationEraser(IRepository<IntercompanyRelation> relations, IRepository<IntercompanyAccountMapping> mappings)
{
    /// <summary>
    /// Removes a relation with its account mappings.
    /// </summary>
    /// <param name="relation">The relation.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task that completes when the rows are marked as removed.</returns>
    public async Task RemoveAsync(IntercompanyRelation relation, CancellationToken cancellationToken)
    {
        foreach (var mapping in await mappings.ListAsync(m => m.RelationId == relation.Id, cancellationToken).ConfigureAwait(false))
        {
            mappings.Remove(mapping);
        }

        relations.Remove(relation);
    }

    /// <summary>
    /// Removes all the relations of a group with their account mappings.
    /// </summary>
    /// <param name="groupId">The group.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task that completes when the rows are marked as removed.</returns>
    public async Task RemoveOfGroupAsync(Guid groupId, CancellationToken cancellationToken)
    {
        foreach (var relation in await relations.ListAsync(r => r.GroupId == groupId, cancellationToken).ConfigureAwait(false))
        {
            await RemoveAsync(relation, cancellationToken).ConfigureAwait(false);
        }
    }

    /// <summary>
    /// Removes the relations of a group in which a company takes part, with their account mappings.
    /// </summary>
    /// <param name="groupId">The group.</param>
    /// <param name="tenantId">The tenant of the company.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task that completes when the rows are marked as removed.</returns>
    public async Task RemoveOfMemberAsync(Guid groupId, Guid tenantId, CancellationToken cancellationToken)
    {
        foreach (var relation in await relations.ListAsync(r => r.GroupId == groupId && (r.EntityATenantId == tenantId || r.EntityBTenantId == tenantId), cancellationToken).ConfigureAwait(false))
        {
            await RemoveAsync(relation, cancellationToken).ConfigureAwait(false);
        }
    }
}
