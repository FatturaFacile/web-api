// <copyright file="StartImpersonationCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Iam.Audit;
using FatturaFacile.Application.Iam.Common;
using FatturaFacile.Application.Iam.Roles;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Iam;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Iam.Impersonation;

/// <summary>
/// Handles <see cref="StartImpersonationCommand"/>: only an owner, never of oneself, of another owner or of a platform
/// administrator, always with a recorded consent and for 30 minutes at most.
/// </summary>
/// <param name="access">The caller.</param>
/// <param name="memberships">The memberships.</param>
/// <param name="accounts">The accounts.</param>
/// <param name="sessions">The sessions.</param>
/// <param name="issuer">The token issuer.</param>
/// <param name="audit">The security audit.</param>
/// <param name="clock">The clock.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class StartImpersonationCommandHandler(
    RoleAccess access,
    IRepository<TenantMembership> memberships,
    IAccountGateway accounts,
    IRepository<UserSession> sessions,
    IImpersonationTokenIssuer issuer,
    ISecurityAuditWriter audit,
    IDateTimeProvider clock,
    IUnitOfWork unitOfWork) : IRequestHandler<StartImpersonationCommand, ImpersonationGrantDto>
{
    /// <inheritdoc/>
    public Task<ImpersonationGrantDto> Handle(StartImpersonationCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static ForbiddenAccessException Refused(string message) => new("impersonation_refused", message);

    private async Task<ImpersonationGrantDto> HandleCoreAsync(StartImpersonationCommand request, CancellationToken cancellationToken)
    {
        _ = await access.RequireAsync(PermissionCatalog.UsersUpdate, cancellationToken).ConfigureAwait(false);
        var tenantId = access.GetTenantId();
        var actorId = access.GetUserId();
        var userId = request.UserId;
        var target = await memberships.ListAsync(m => m.TenantId == tenantId && m.UserId == userId, cancellationToken).ConfigureAwait(false);
        if (target.Count == 0)
        {
            throw EntityNotFoundException.For("User", userId);
        }

        if (userId == actorId)
        {
            throw Refused("You cannot impersonate yourself.");
        }

        if (!await memberships.AnyAsync(m => m.TenantId == tenantId && m.UserId == actorId && m.Role == TenantRoles.Owner && m.SuspendedAt == null, cancellationToken).ConfigureAwait(false))
        {
            throw Refused("Only an owner can start an impersonation.");
        }

        if (string.Equals(target[0].Role, TenantRoles.Owner, StringComparison.Ordinal))
        {
            throw Refused("An owner cannot be impersonated.");
        }

        var account = await accounts.FindByIdAsync(userId, cancellationToken).ConfigureAwait(false);
        if (account?.IsActive != true || account.IsPlatformAdmin || target[0].SuspendedAt is not null)
        {
            throw Refused("This account cannot be impersonated.");
        }

        var now = clock.UtcNow;
        var expiresAt = now.AddMinutes(request.Input.TtlMinutes ?? ImpersonationSessions.MaxMinutes);
        var session = new UserSession(userId, SessionKinds.Token, now);
        session.Describe(ImpersonationSessions.MethodFor(actorId), ipAddress: null, userAgent: null);
        session.AttachTenant(tenantId);
        await sessions.AddAsync(session, cancellationToken).ConfigureAwait(false);
        await audit.RecordAsync(
            new SecurityAuditRecord { EventType = SecurityAuditEvents.ImpersonationStarted, SubjectUserId = userId, Reason = request.Input.ConsentReference!.Trim() },
            cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);

        var token = await issuer.IssueAsync(new ImpersonationTicket(userId, actorId, tenantId, session.Id, expiresAt), cancellationToken).ConfigureAwait(false);
        return new ImpersonationGrantDto(token, expiresAt);
    }
}
