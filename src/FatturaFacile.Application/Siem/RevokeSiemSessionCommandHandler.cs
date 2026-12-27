// <copyright file="RevokeSiemSessionCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Iam;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Siem;
using MediatR;

namespace FatturaFacile.Application.Siem;

/// <summary>Handles <see cref="RevokeSiemSessionCommand"/>.</summary>
/// <param name="sessions">The sessions.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="tenants">The tenant.</param>
/// <param name="currentUser">The current user.</param>
/// <param name="clock">The clock.</param>
/// <param name="recorder">The access audit log.</param>
/// <param name="presenter">The presenter.</param>
public sealed class RevokeSiemSessionCommandHandler(
    IRepository<UserSession> sessions,
    IUnitOfWork unitOfWork,
    ITenantProvider tenants,
    ICurrentUserService currentUser,
    IDateTimeProvider clock,
    AccessAuditRecorder recorder,
    SiemSessionPresenter presenter)
    : IRequestHandler<RevokeSiemSessionCommand, SiemSessionDto>
{
    /// <inheritdoc/>
    public Task<SiemSessionDto> Handle(RevokeSiemSessionCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<SiemSessionDto> HandleCoreAsync(RevokeSiemSessionCommand request, CancellationToken cancellationToken)
    {
        var tenant = SiemScope.Tenant(tenants);
        var me = SiemScope.Actor(currentUser);
        var session = await sessions.GetByIdAsync(request.SessionId, cancellationToken).ConfigureAwait(false);
        if (session is null || (session.TenantId != tenant && !(session.TenantId is null && session.UserId == me)))
        {
            throw EntityNotFoundException.For("Session", request.SessionId);
        }

        if (session.UserId != me && !request.AsAdministrator)
        {
            throw new ForbiddenAccessException("siem_session_not_yours", "You can only end your own sessions.");
        }

        if (!session.IsRevoked)
        {
            var reason = session.UserId == me ? SessionRevocationReasons.User : SessionRevocationReasons.Administrator;
            session.Revoke(clock.UtcNow, me, reason);
            sessions.Update(session);
            _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
            var metadata = new Dictionary<string, object?>(StringComparer.Ordinal) { ["session_id"] = session.Id, ["revoked_by"] = me, ["reason"] = reason };
            await recorder.RecordAsync(
                new AccessAttempt(AccessEventTypes.SessionRevoked)
                {
                    TenantId = tenant,
                    UserId = session.UserId,
                    Platform = session.ClientPlatform,
                    IsSysadminAction = session.UserId != me,
                    Metadata = metadata,
                },
                cancellationToken).ConfigureAwait(false);
        }

        var items = await presenter.PresentAsync([session], tenant, cancellationToken).ConfigureAwait(false);
        return items[0];
    }
}
