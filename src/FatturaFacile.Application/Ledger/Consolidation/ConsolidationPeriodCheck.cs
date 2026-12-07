// <copyright file="ConsolidationPeriodCheck.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Ledger.Consolidation;

/// <summary>
/// Checks, for the validators of the requests that name a fiscal period of a group, that the period exists for the tenant. A group that
/// does not exist (or belongs to another tenant) passes the check so that the handler answers 404 for it, like the route binding of
/// Laravel does before the validation of the request.
/// </summary>
/// <param name="groups">The group repository.</param>
/// <param name="periods">The fiscal period repository.</param>
public sealed class ConsolidationPeriodCheck(IRepository<ConsolidationGroup> groups, IRepository<FiscalPeriod> periods)
{
    /// <summary>
    /// Tells whether a fiscal period exists, or the group does not.
    /// </summary>
    /// <param name="groupId">The group.</param>
    /// <param name="fiscalPeriodId">The fiscal period.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns><see langword="true"/> when the period exists, or the group is not visible to the caller.</returns>
    public async Task<bool> ExistsOrGroupMissingAsync(Guid groupId, Guid? fiscalPeriodId, CancellationToken cancellationToken) =>
        !await groups.AnyAsync(g => g.Id == groupId, cancellationToken).ConfigureAwait(false)
        || await periods.AnyAsync(p => p.Id == fiscalPeriodId, cancellationToken).ConfigureAwait(false);
}
