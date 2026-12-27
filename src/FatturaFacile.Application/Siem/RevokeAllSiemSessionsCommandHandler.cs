// <copyright file="RevokeAllSiemSessionsCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Linq.Expressions;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Iam.Common;
using FatturaFacile.Domain.Iam;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Siem;
using MediatR;

namespace FatturaFacile.Application.Siem;

/// <summary>Handles <see cref="RevokeAllSiemSessionsCommand"/>.</summary>
/// <param name="sessions">The sessions.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="tenants">The tenant.</param>
/// <param name="currentUser">The current user.</param>
/// <param name="clock">The clock.</param>
/// <param name="client">The client.</param>
/// <param name="recorder">The access audit log.</param>
public sealed class RevokeAllSiemSessionsCommandHandler(
    IRepository<UserSession> sessions,
    IUnitOfWork unitOfWork,
    ITenantProvider tenants,
    ICurrentUserService currentUser,
    IDateTimeProvider clock,
    IClientInfo client,
    AccessAuditRecorder recorder)
    : IRequestHandler<RevokeAllSiemSessionsCommand, int>
{
    /// <inheritdoc/>
    public Task<int> Handle(RevokeAllSiemSessionsCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static Expression<Func<UserSession, bool>> Open(Guid tenant, Guid? target) => target is { } user
        ? s => s.RevokedAt == null && s.UserId == user && (s.TenantId == tenant || s.TenantId == null)
        : s => s.RevokedAt == null && s.TenantId == tenant;

    private async Task<int> HandleCoreAsync(RevokeAllSiemSessionsCommand request, CancellationToken cancellationToken)
    {
        var tenant = SiemScope.Tenant(tenants);
        var me = SiemScope.Actor(currentUser);
        var target = request.MineOnly ? me : request.UserId;
        var kept = request.ExceptCurrent ?? true ? client.CurrentSessionId : null;
        var open = await sessions.ListAsync(Open(tenant, target), cancellationToken).ConfigureAwait(false);
        var reason = target is null ? SessionRevocationReasons.Administrator : SessionRevocationReasons.AllDevices;
        var revoked = 0;
        foreach (var session in open.Where(s => s.Id != kept))
        {
            session.Revoke(clock.UtcNow, me, reason);
            sessions.Update(session);
            revoked++;
        }

        if (revoked == 0)
        {
            return 0;
        }

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        var metadata = new Dictionary<string, object?>(StringComparer.Ordinal)
        {
            ["revoked_sessions"] = revoked,
            ["scope"] = target is null ? "tenant" : "user",
            ["revoked_by"] = me,
            ["reason"] = reason,
        };
        await recorder.RecordAsync(
            new AccessAttempt(AccessEventTypes.SessionRevoked) { TenantId = tenant, UserId = target ?? me, IsSysadminAction = target != me, Metadata = metadata },
            cancellationToken).ConfigureAwait(false);
        return revoked;
    }
}
