// <copyright file="RevokeSessionCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.Iam.Audit;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Iam;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Iam.Sessions;

/// <summary>
/// Handles <see cref="RevokeSessionCommand"/>: an unknown, revoked or foreign session, or one of another kind, is a 404.
/// </summary>
/// <param name="currentUser">The current user.</param>
/// <param name="sessions">The session repository.</param>
/// <param name="audit">The audit trail.</param>
/// <param name="clock">The clock.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class RevokeSessionCommandHandler(
    ICurrentUserService currentUser,
    IRepository<UserSession> sessions,
    ISecurityAuditWriter audit,
    IDateTimeProvider clock,
    IUnitOfWork unitOfWork) : IRequestHandler<RevokeSessionCommand, bool>
{
    /// <inheritdoc/>
    public Task<bool> Handle(RevokeSessionCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static bool IsOwnedActive(UserSession session, Guid userId, string? kind)
    {
        var kindMatches = kind is null || string.Equals(session.Kind, kind, StringComparison.Ordinal);
        return session.UserId == userId && !session.IsRevoked && kindMatches;
    }

    private async Task<bool> HandleCoreAsync(RevokeSessionCommand request, CancellationToken cancellationToken)
    {
        var userId = currentUser.UserId ?? throw new UnauthenticatedException();
        var session = await sessions.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false);
        if (session is null || !IsOwnedActive(session, userId, request.Kind))
        {
            throw EntityNotFoundException.For(nameof(UserSession), request.Id);
        }

        session.Revoke(clock.UtcNow);
        sessions.Update(session);
        await audit.RecordAsync(new SecurityAuditRecord { EventType = SecurityAuditEvents.SessionRevoked, SubjectUserId = userId }, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return true;
    }
}
