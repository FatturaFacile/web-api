// <copyright file="RevokeOtherSessionsCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Iam.Audit;
using FatturaFacile.Application.Iam.Common;
using FatturaFacile.Domain.Iam;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Iam.Sessions;

/// <summary>
/// Handles <see cref="RevokeOtherSessionsCommand"/>.
/// </summary>
/// <param name="confirmation">The password confirmation guard.</param>
/// <param name="sessions">The session repository.</param>
/// <param name="client">The client of the request.</param>
/// <param name="audit">The audit trail.</param>
/// <param name="clock">The clock.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class RevokeOtherSessionsCommandHandler(
    PasswordConfirmationGuard confirmation,
    IRepository<UserSession> sessions,
    IClientInfo client,
    ISecurityAuditWriter audit,
    IDateTimeProvider clock,
    IUnitOfWork unitOfWork) : IRequestHandler<RevokeOtherSessionsCommand, int>
{
    /// <inheritdoc/>
    public Task<int> Handle(RevokeOtherSessionsCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<int> HandleCoreAsync(RevokeOtherSessionsCommand request, CancellationToken cancellationToken)
    {
        var userId = await confirmation.RequireAsync(request.CurrentPassword, cancellationToken).ConfigureAwait(false);
        var currentId = client.CurrentSessionId;
        var others = await sessions.ListAsync(s => s.UserId == userId && s.RevokedAt == null && s.Id != currentId, cancellationToken).ConfigureAwait(false);
        var now = clock.UtcNow;
        foreach (var session in others)
        {
            session.Revoke(now);
            sessions.Update(session);
        }

        await audit.RecordAsync(new SecurityAuditRecord { EventType = SecurityAuditEvents.SessionsRevoked, SubjectUserId = userId }, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return others.Count;
    }
}
