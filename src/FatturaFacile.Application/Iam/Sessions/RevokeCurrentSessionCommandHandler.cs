// <copyright file="RevokeCurrentSessionCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.Iam.Audit;
using FatturaFacile.Application.Iam.Common;
using FatturaFacile.Application.Iam.Impersonation;
using FatturaFacile.Domain.Iam;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Iam.Sessions;

/// <summary>
/// Handles <see cref="RevokeCurrentSessionCommand"/>: ends the session identified by the request claims so that
/// the cookie or the bearer token stops working immediately. A request without a session claim, or whose session is
/// already gone, is a successful no-op (sign-out is idempotent).
/// </summary>
/// <param name="currentUser">The current user.</param>
/// <param name="client">The client information carrying the current session identifier.</param>
/// <param name="sessions">The session repository.</param>
/// <param name="audit">The audit trail.</param>
/// <param name="clock">The clock.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class RevokeCurrentSessionCommandHandler(
    ICurrentUserService currentUser,
    IClientInfo client,
    IRepository<UserSession> sessions,
    ISecurityAuditWriter audit,
    IDateTimeProvider clock,
    IUnitOfWork unitOfWork) : IRequestHandler<RevokeCurrentSessionCommand, bool>
{
    /// <inheritdoc/>
    public Task<bool> Handle(RevokeCurrentSessionCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(cancellationToken);
    }

    private async Task<bool> HandleCoreAsync(CancellationToken cancellationToken)
    {
        var userId = currentUser.UserId ?? throw new UnauthenticatedException();
        if (client.CurrentSessionId is not { } sessionId)
        {
            return false;
        }

        var session = await sessions.GetByIdAsync(sessionId, cancellationToken).ConfigureAwait(false);
        if (session is null || session.UserId != userId || session.IsRevoked)
        {
            return false;
        }

        session.Revoke(clock.UtcNow);
        sessions.Update(session);
        var impersonated = session.AuthMethod.StartsWith(ImpersonationSessions.MethodPrefix, StringComparison.Ordinal);
        var record = new SecurityAuditRecord
        {
            EventType = impersonated ? SecurityAuditEvents.ImpersonationEnded : SecurityAuditEvents.SessionRevoked,
            SubjectUserId = userId,
            Reason = "logout",
        };
        await audit.RecordAsync(record, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return true;
    }
}
