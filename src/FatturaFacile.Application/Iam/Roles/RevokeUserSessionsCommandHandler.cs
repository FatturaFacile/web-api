// <copyright file="RevokeUserSessionsCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Iam.Audit;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Iam;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Iam.Roles;

/// <summary>Handles <see cref="RevokeUserSessionsCommand"/>.</summary>
/// <param name="access">The caller.</param>
/// <param name="memberships">The memberships.</param>
/// <param name="sessions">The sessions.</param>
/// <param name="audit">The security audit.</param>
/// <param name="clock">The clock.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class RevokeUserSessionsCommandHandler(RoleAccess access, IRepository<TenantMembership> memberships, IRepository<UserSession> sessions, ISecurityAuditWriter audit, IDateTimeProvider clock, IUnitOfWork unitOfWork) : IRequestHandler<RevokeUserSessionsCommand, int>
{
    /// <inheritdoc/>
    public Task<int> Handle(RevokeUserSessionsCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<int> HandleCoreAsync(RevokeUserSessionsCommand request, CancellationToken cancellationToken)
    {
        _ = await access.RequireAsync(PermissionCatalog.UsersUpdate, cancellationToken).ConfigureAwait(false);
        var tenantId = access.GetTenantId();
        var actorId = access.GetUserId();
        var userId = request.UserId;
        if (!await memberships.AnyAsync(m => m.TenantId == tenantId && m.UserId == userId, cancellationToken).ConfigureAwait(false))
        {
            throw EntityNotFoundException.For("User", userId);
        }

        if (userId == actorId)
        {
            throw RoleErrors.OwnSessions();
        }

        var open = await sessions.ListAsync(s => s.UserId == userId && s.RevokedAt == null, cancellationToken).ConfigureAwait(false);
        var now = clock.UtcNow;
        foreach (var session in open)
        {
            session.Revoke(now, actorId, "admin_revoked");
            sessions.Update(session);
        }

        await audit.RecordAsync(new SecurityAuditRecord { EventType = SecurityAuditEvents.SessionsRevokedByAdministrator, SubjectUserId = userId }, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return open.Count;
    }
}
