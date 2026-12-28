// <copyright file="UserSessionRegistry.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Iam.Common;
using FatturaFacile.Application.Siem;
using FatturaFacile.Domain.Iam;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Iam.Sessions;

/// <summary>
/// <see cref="IUserSessionRegistry"/> over the session repository and the security policy of the tenant.
/// </summary>
/// <param name="sessions">The session repository.</param>
/// <param name="policies">The policy provider.</param>
/// <param name="client">The client of the request.</param>
/// <param name="clock">The clock.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="origin">Completes new sessions with their origin.</param>
public sealed class UserSessionRegistry(
    IRepository<UserSession> sessions,
    ISecurityPolicyProvider policies,
    IClientInfo client,
    IDateTimeProvider clock,
    IUnitOfWork unitOfWork,
    ISessionOriginStamper? origin = null) : IUserSessionRegistry
{
    /// <summary>
    /// The minimum delay between two recorded activities of a session.
    /// </summary>
    public static readonly TimeSpan ActivityGranularity = TimeSpan.FromMinutes(1);

    /// <inheritdoc/>
    public async Task<Guid> OpenAsync(Guid userId, Guid? tenantId, CancellationToken cancellationToken)
    {
        var now = clock.UtcNow;
        var kind = client.UsesCookies ? SessionKinds.Session : SessionKinds.Token;
        var ip = client.IpAddress;
        var agent = client.UserAgent;
        // Impersonation sessions are neither reused by the member nor counted against the member's limit.
        var open = (await sessions.ListAsync(s => s.UserId == userId && s.RevokedAt == null, cancellationToken).ConfigureAwait(false))
            .Where(s => !s.AuthMethod.StartsWith(Impersonation.ImpersonationSessions.MethodPrefix, StringComparison.Ordinal))
            .ToList();
        var same = open.FirstOrDefault(s => string.Equals(s.Kind, kind, StringComparison.Ordinal) && string.Equals(s.IpAddress, ip, StringComparison.Ordinal) && string.Equals(s.UserAgent, agent, StringComparison.Ordinal));
        if (same is not null)
        {
            same.Touch(now);
            sessions.Update(same);
            _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
            return same.Id;
        }

        var policy = await policies.ForTenantAsync(tenantId, cancellationToken).ConfigureAwait(false);
        if (policy.MaxConcurrentSessions is { } limit)
        {
            foreach (var surplus in open.OrderBy(s => s.LastActivityAt).Take(Math.Max(0, open.Count - limit + 1)))
            {
                surplus.Revoke(now);
                sessions.Update(surplus);
            }
        }

        var session = new UserSession(userId, kind, now);
        session.Describe("password", ip, agent);
        session.AttachTenant(tenantId);
        origin?.Stamp(session);
        await sessions.AddAsync(session, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return session.Id;
    }

    /// <inheritdoc/>
    public async Task<SessionValidation> ValidateAsync(Guid sessionId, Guid userId, CancellationToken cancellationToken)
    {
        var session = await sessions.GetByIdAsync(sessionId, cancellationToken).ConfigureAwait(false);
        if (!IsLive(session, userId))
        {
            return SessionValidation.Revoked;
        }

        var now = clock.UtcNow;
        var policy = await policies.ForTenantAsync(session!.TenantId, cancellationToken).ConfigureAwait(false);
        if (IsExpired(session, policy, now))
        {
            session.Revoke(now);
            sessions.Update(session);
            _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
            return SessionValidation.Expired;
        }

        if (now - session.LastActivityAt >= ActivityGranularity)
        {
            session.Touch(now);
            sessions.Update(session);
            _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        }

        return SessionValidation.Valid;
    }

    private static bool IsLive(UserSession? session, Guid userId) => session is { IsRevoked: false } && session.UserId == userId;

    private static bool IsExpired(UserSession session, SecurityPolicyValues policy, DateTime now)
    {
        var idle = policy.SessionIdleTimeoutMinutes is { } minutes && now - session.LastActivityAt > TimeSpan.FromMinutes(minutes);
        var absolute = policy.SessionAbsoluteTimeoutHours is { } hours && now - session.StartedAt > TimeSpan.FromHours(hours);
        return idle || absolute;
    }
}
