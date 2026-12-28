// <copyright file="EndImpersonationCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Iam.Audit;
using FatturaFacile.Application.Iam.Roles;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Iam;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Iam.Impersonation;

/// <summary>Handles <see cref="EndImpersonationCommand"/>.</summary>
/// <param name="access">The caller.</param>
/// <param name="memberships">The memberships.</param>
/// <param name="sessions">The sessions.</param>
/// <param name="audit">The security audit.</param>
/// <param name="clock">The clock.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class EndImpersonationCommandHandler(
    RoleAccess access,
    IRepository<TenantMembership> memberships,
    IRepository<UserSession> sessions,
    ISecurityAuditWriter audit,
    IDateTimeProvider clock,
    IUnitOfWork unitOfWork) : IRequestHandler<EndImpersonationCommand, int>
{
    /// <inheritdoc/>
    public Task<int> Handle(EndImpersonationCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<int> HandleCoreAsync(EndImpersonationCommand request, CancellationToken cancellationToken)
    {
        _ = await access.RequireAsync(PermissionCatalog.UsersUpdate, cancellationToken).ConfigureAwait(false);
        var tenantId = access.GetTenantId();
        var actorId = access.GetUserId();
        var userId = request.UserId;
        if (!await memberships.AnyAsync(m => m.TenantId == tenantId && m.UserId == userId, cancellationToken).ConfigureAwait(false))
        {
            throw EntityNotFoundException.For("User", userId);
        }

        var method = ImpersonationSessions.MethodFor(actorId);
        var open = await sessions
            .ListAsync(s => s.UserId == userId && s.TenantId == tenantId && s.AuthMethod == method && s.RevokedAt == null, cancellationToken)
            .ConfigureAwait(false);
        if (open.Count == 0)
        {
            return 0;
        }

        var now = clock.UtcNow;
        foreach (var session in open)
        {
            session.Revoke(now, actorId, "impersonation_ended");
            sessions.Update(session);
        }

        await audit.RecordAsync(new SecurityAuditRecord { EventType = SecurityAuditEvents.ImpersonationEnded, SubjectUserId = userId }, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return open.Count;
    }
}
