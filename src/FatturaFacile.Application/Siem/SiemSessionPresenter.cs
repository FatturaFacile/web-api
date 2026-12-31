// <copyright file="SiemSessionPresenter.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Iam.Common;
using FatturaFacile.Domain.Iam;

namespace FatturaFacile.Application.Siem;

/// <summary>Turns sessions into their representation, with the expiry of the tenant policy.</summary>
/// <param name="policies">The security policies.</param>
/// <param name="client">The client of the request.</param>
/// <param name="clock">The clock.</param>
/// <param name="directory">The names of the users.</param>
/// <param name="mapper">The mapper.</param>
public sealed class SiemSessionPresenter(ISecurityPolicyProvider policies, IClientInfo client, IDateTimeProvider clock, SiemDirectory directory, IMapper mapper)
{
    /// <summary>The oldest start of a session that the policy has not expired.</summary>
    /// <param name="tenantId">The tenant.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The instant.</returns>
    public async Task<DateTime> OldestLiveStartAsync(Guid tenantId, CancellationToken cancellationToken)
    {
        var policy = await policies.ForTenantAsync(tenantId, cancellationToken).ConfigureAwait(false);
        return policy.SessionAbsoluteTimeoutHours is { } hours ? clock.UtcNow.AddHours(-hours) : DateTime.MinValue;
    }

    /// <summary>Presents sessions.</summary>
    /// <param name="sessions">The sessions.</param>
    /// <param name="tenantId">The tenant.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The representations.</returns>
    public Task<IReadOnlyList<SiemSessionDto>> PresentAsync(IReadOnlyList<UserSession> sessions, Guid tenantId, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(sessions);
        return PresentCoreAsync(sessions, tenantId, cancellationToken);
    }

    private async Task<IReadOnlyList<SiemSessionDto>> PresentCoreAsync(IReadOnlyList<UserSession> sessions, Guid tenantId, CancellationToken cancellationToken)
    {
        var policy = await policies.ForTenantAsync(tenantId, cancellationToken).ConfigureAwait(false);
        var users = await directory.LookupAsync(sessions.Select(s => (Guid?)s.UserId), cancellationToken).ConfigureAwait(false);
        var current = client.CurrentSessionId;
        return
        [
            .. sessions.Select(s =>
            {
                DateTime? expires = policy.SessionAbsoluteTimeoutHours is { } hours ? s.StartedAt.AddHours(hours) : null;
                var live = expires is null || expires > clock.UtcNow ? "active" : "expired";
                return mapper.Map<SiemSessionDto>(s) with
                {
                    User = users.GetValueOrDefault(s.UserId),
                    ExpiresAt = expires,
                    IsCurrent = current == s.Id,
                    Status = s.IsRevoked ? "revoked" : live,
                };
            }),
        ];
    }
}
