// <copyright file="IntercompanyReconciliationAccess.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Intercompany;
using FatturaFacile.Domain.Ledger;

namespace FatturaFacile.Application.Intercompany;

/// <summary>
/// Reads the batches and items the user may work on.
/// </summary>
/// <param name="repositories">The reconciliation records.</param>
/// <param name="scope">The group access.</param>
public sealed class IntercompanyReconciliationAccess(IntercompanyReconciliationRepositories repositories, IntercompanyGroupScope scope)
{
    /// <summary>Reads a batch.</summary>
    /// <param name="id">The identifier of the batch.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The batch.</returns>
    /// <exception cref="FatturaFacile.Domain.Exceptions.EntityNotFoundException">When the record is missing.</exception>
    public async Task<IntercompanyReconciliationBatch> BatchAsync(Guid id, CancellationToken cancellationToken)
    {
        var batch = await repositories.Batches.GetByIdAsync(id, cancellationToken).ConfigureAwait(false) ?? throw IntercompanyErrors.Missing();
        _ = await scope.GetAsync(batch.GroupId, cancellationToken).ConfigureAwait(false);
        return batch;
    }

    /// <summary>Reads a tracked item whose entities are still in the group.</summary>
    /// <param name="id">The item.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The item and its group.</returns>
    /// <exception cref="FatturaFacile.Domain.Exceptions.EntityNotFoundException">When the record is missing.</exception>
    /// <exception cref="FatturaFacile.Domain.Exceptions.BusinessRuleViolationException">When an entity left the group.</exception>
    public async Task<(IntercompanyReconciliationItem Item, ConsolidationGroup Group)> ItemAsync(Guid id, CancellationToken cancellationToken)
    {
        var item = await repositories.Items.GetByIdAsync(id, cancellationToken).ConfigureAwait(false) ?? throw IntercompanyErrors.Missing();
        var group = await scope.GetAsync(item.GroupId, cancellationToken).ConfigureAwait(false);
        var entities = await scope.EntityIdsAsync(group, cancellationToken).ConfigureAwait(false);
        return entities.Contains(item.EntityATenantId) && entities.Contains(item.EntityBTenantId)
            ? (item, group)
            : throw IntercompanyErrors.EntityNotInGroup();
    }
}
