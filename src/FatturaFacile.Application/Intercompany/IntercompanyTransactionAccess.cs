// <copyright file="IntercompanyTransactionAccess.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Intercompany;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Intercompany;

/// <summary>
/// Reads a transaction link the user may work on: its group is readable and both its entities are still in it.
/// </summary>
/// <param name="links">The links.</param>
/// <param name="scope">The group access.</param>
public sealed class IntercompanyTransactionAccess(IRepository<IntercompanyTransactionLink> links, IntercompanyGroupScope scope)
{
    /// <summary>Reads a tracked link.</summary>
    /// <param name="id">The link.</param>
    /// <param name="expectedVersion">The version the change is based on, when stated.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The link and its group.</returns>
    /// <exception cref="FatturaFacile.Domain.Exceptions.EntityNotFoundException">When the record is missing.</exception>
    /// <exception cref="FatturaFacile.Domain.Exceptions.BusinessRuleViolationException">When an entity left the group.</exception>
    /// <exception cref="FatturaFacile.Domain.Exceptions.ConflictException">When the state or the version does not allow the change.</exception>
    public async Task<(IntercompanyTransactionLink Link, ConsolidationGroup Group)> GetAsync(Guid id, int? expectedVersion, CancellationToken cancellationToken)
    {
        var link = await links.GetByIdAsync(id, cancellationToken).ConfigureAwait(false) ?? throw IntercompanyErrors.Missing();
        var group = await scope.GetAsync(link.GroupId, cancellationToken).ConfigureAwait(false);
        var entities = await scope.EntityIdsAsync(group, cancellationToken).ConfigureAwait(false);
        Ensure(link, entities, expectedVersion);
        return (link, group);
    }

    private static void Ensure(IntercompanyTransactionLink link, IReadOnlyList<Guid> entities, int? expectedVersion)
    {
        if (!entities.Contains(link.SourceTenantId) || !entities.Contains(link.MirrorTenantId))
        {
            throw IntercompanyErrors.EntityNotInGroup();
        }

        if (expectedVersion is { } expected && link.Version != expected)
        {
            throw IntercompanyErrors.StaleVersion();
        }
    }
}
