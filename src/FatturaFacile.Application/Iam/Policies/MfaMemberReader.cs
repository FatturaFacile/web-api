// <copyright file="MfaMemberReader.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Iam.Policies;

/// <summary>
/// Reads the members of a tenant together with their second factor state.
/// </summary>
/// <param name="memberships">The membership repository.</param>
/// <param name="directory">The second factor directory.</param>
public sealed class MfaMemberReader(IRepository<TenantMembership> memberships, IMfaDirectory directory)
{
    /// <summary>
    /// The status of a member with a second factor.
    /// </summary>
    public const string Enrolled = "enrolled";

    /// <summary>
    /// The status of a member without a second factor.
    /// </summary>
    public const string NotEnrolled = "not_enrolled";

    /// <summary>
    /// Lists every member of a tenant, ordered by name.
    /// </summary>
    /// <param name="tenantId">The tenant.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The members.</returns>
    public async Task<IReadOnlyList<MfaReportRowDto>> ListAsync(Guid tenantId, CancellationToken cancellationToken)
    {
        var rows = await memberships.ListAsync(m => m.TenantId == tenantId, cancellationToken).ConfigureAwait(false);
        var accounts = await directory.ListAsync([.. rows.Select(m => m.UserId)], cancellationToken).ConfigureAwait(false);
        var byId = accounts.ToDictionary(a => a.Id);
        return
        [
            .. rows
                .Where(m => byId.ContainsKey(m.UserId))
                .Select(m => ToRow(m, byId[m.UserId]))
                .OrderBy(r => r.Name, StringComparer.OrdinalIgnoreCase),
        ];
    }

    private static MfaReportRowDto ToRow(TenantMembership membership, MfaAccount account) => new(
        account.Id,
        account.Name,
        account.Email,
        membership.Role,
        membership.IsSuspended,
        account.TwoFactorEnabled,
        account.TwoFactorConfirmedAt,
        account.TwoFactorEnabled ? Enrolled : NotEnrolled);
}
