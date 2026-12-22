// <copyright file="LogoutPortalSessionCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Portal.Common;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Portal.Auth;

/// <summary>
/// Handles <see cref="LogoutPortalSessionCommand"/>.
/// </summary>
/// <param name="tokenService">The portal token service.</param>
/// <param name="timeProvider">The time provider.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class LogoutPortalSessionCommandHandler(
    PortalTokenService tokenService,
    TimeProvider timeProvider,
    IUnitOfWork unitOfWork)
    : IRequestHandler<LogoutPortalSessionCommand, Unit>
{
    /// <inheritdoc/>
    public Task<Unit> Handle(LogoutPortalSessionCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<Unit> HandleCoreAsync(LogoutPortalSessionCommand request, CancellationToken cancellationToken)
    {
        var session = await tokenService.ResolveTokenAsync(request.BearerToken, PortalAccessToken.SessionTokenType, cancellationToken).ConfigureAwait(false);
        session.Revoke(timeProvider.GetUtcNow().UtcDateTime);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);

        _ = await tokenService.LogActivityAsync(
            session,
            "portal_logout",
            client: new PortalClientInfo(request.IpAddress, request.UserAgent),
            cancellationToken: cancellationToken).ConfigureAwait(false);

        return Unit.Value;
    }
}
