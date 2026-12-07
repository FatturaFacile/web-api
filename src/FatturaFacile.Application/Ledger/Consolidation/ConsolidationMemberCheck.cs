// <copyright file="ConsolidationMemberCheck.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Ledger.Consolidation;

/// <summary>
/// Checks, for the validators of the requests that work on a group, that a tenant is a member of the group. A group that does not exist
/// (or belongs to another tenant) passes the check so that the handler answers 404 for it, like the route binding of Laravel does before
/// the validation of the body.
/// </summary>
/// <param name="groups">The group repository.</param>
/// <param name="members">The member repository.</param>
public sealed class ConsolidationMemberCheck(IRepository<ConsolidationGroup> groups, IRepository<ConsolidationMember> members)
{
    /// <summary>
    /// Tells whether a tenant is a member of a group, or the group does not exist.
    /// </summary>
    /// <param name="groupId">The group.</param>
    /// <param name="tenantId">The tenant.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns><see langword="true"/> when the tenant is a member, or the group is not visible to the caller.</returns>
    public async Task<bool> IsMemberOrGroupMissingAsync(Guid groupId, Guid? tenantId, CancellationToken cancellationToken) =>
        !await groups.AnyAsync(g => g.Id == groupId, cancellationToken).ConfigureAwait(false)
        || await members.AnyAsync(m => m.GroupId == groupId && m.MemberTenantId == tenantId, cancellationToken).ConfigureAwait(false);
}
