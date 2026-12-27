// <copyright file="GetAccessReviewQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Settings.TenantUsers;
using FatturaFacile.Domain.Iam;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Iam.Roles;

/// <summary>Handles <see cref="GetAccessReviewQuery"/>.</summary>
/// <param name="access">The caller.</param>
/// <param name="memberships">The memberships.</param>
/// <param name="roles">The roles.</param>
/// <param name="assignments">The role assignments.</param>
/// <param name="sessions">The sessions.</param>
/// <param name="directory">The account directory.</param>
/// <param name="clock">The clock.</param>
public sealed class GetAccessReviewQueryHandler(RoleAccess access, IRepository<TenantMembership> memberships, IRepository<Role> roles, IRepository<RoleAssignment> assignments, IRepository<UserSession> sessions, IMemberDirectory directory, IDateTimeProvider clock) : IRequestHandler<GetAccessReviewQuery, IReadOnlyList<AccessReviewRowDto>>
{
    /// <summary>A member without activity for this many days is flagged.</summary>
    public const int InactiveAfterDays = 90;

    /// <inheritdoc/>
    public Task<IReadOnlyList<AccessReviewRowDto>> Handle(GetAccessReviewQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(cancellationToken);
    }

    private async Task<IReadOnlyList<AccessReviewRowDto>> HandleCoreAsync(CancellationToken cancellationToken)
    {
        _ = await access.RequireAsync(PermissionCatalog.UsersView, cancellationToken).ConfigureAwait(false);
        var tenantId = access.GetTenantId();
        var members = await memberships.ListAsync(m => m.TenantId == tenantId, cancellationToken).ConfigureAwait(false);
        var userIds = members.Select(m => m.UserId).ToList();
        var accounts = (await directory.ListAsync(userIds, cancellationToken).ConfigureAwait(false)).ToDictionary(a => a.Id);
        var assigned = await assignments.ListAsync(a => a.TenantId == tenantId, cancellationToken).ConfigureAwait(false);
        var roleIds = assigned.Select(a => a.RoleId).Distinct().ToList();
        var names = (await roles.ListAsync(r => roleIds.Contains(r.Id), cancellationToken).ConfigureAwait(false)).ToDictionary(r => r.Id, r => r.Name);
        var last = (await sessions.ListAsync(s => userIds.Contains(s.UserId) && !s.AuthMethod.StartsWith(Impersonation.ImpersonationSessions.MethodPrefix), cancellationToken).ConfigureAwait(false))
            .GroupBy(s => s.UserId)
            .ToDictionary(g => g.Key, g => g.Max(s => s.LastActivityAt));
        var threshold = clock.UtcNow.AddDays(-InactiveAfterDays);
        return
        [
            .. members.Where(m => accounts.ContainsKey(m.UserId))
                .Select(m => new AccessReviewRowDto(
                    m.UserId,
                    accounts[m.UserId].Name,
                    accounts[m.UserId].Email,
                    m.Role,
                    [.. assigned.Where(a => a.UserId == m.UserId && names.ContainsKey(a.RoleId)).Select(a => names[a.RoleId]).Order(StringComparer.Ordinal)],
                    last.TryGetValue(m.UserId, out var at) ? at : null,
                    !last.TryGetValue(m.UserId, out var seen) || seen < threshold))
                .OrderBy(r => r.Email, StringComparer.OrdinalIgnoreCase),
        ];
    }
}
