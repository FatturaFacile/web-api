// <copyright file="RevokePasskeyCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.Iam.Audit;
using FatturaFacile.Application.Iam.TwoFactor;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Iam;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Iam.Passkeys;

/// <summary>
/// Handles <see cref="RevokePasskeyCommand"/>. The last strong factor of a user cannot be removed while the tenant
/// security policy requires a second factor.
/// </summary>
/// <param name="currentUser">The signed-in user.</param>
/// <param name="credentials">The credential repository.</param>
/// <param name="twoFactor">The second factor gateway.</param>
/// <param name="requirement">The tenant second factor requirement.</param>
/// <param name="audit">The audit writer.</param>
/// <param name="clock">The clock.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class RevokePasskeyCommandHandler(
    ICurrentUserService currentUser,
    IRepository<WebAuthnCredential> credentials,
    ITwoFactorGateway twoFactor,
    TwoFactorRequirement requirement,
    ISecurityAuditWriter audit,
    IDateTimeProvider clock,
    IUnitOfWork unitOfWork) : IRequestHandler<RevokePasskeyCommand, bool>
{
    /// <inheritdoc/>
    public Task<bool> Handle(RevokePasskeyCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request.Id, cancellationToken);
    }

    private async Task<bool> HandleCoreAsync(Guid id, CancellationToken cancellationToken)
    {
        var userId = currentUser.UserId ?? throw new UnauthenticatedException();
        var credential = await credentials.GetByIdAsync(id, cancellationToken).ConfigureAwait(false);
        if (credential is null || credential.UserId != userId || credential.IsRevoked)
        {
            throw EntityNotFoundException.For(nameof(WebAuthnCredential), id);
        }

        var active = await credentials.CountAsync(c => c.UserId == userId && c.RevokedAt == null, cancellationToken).ConfigureAwait(false);
        if (active <= 1
            && !(await twoFactor.GetStateAsync(userId, cancellationToken).ConfigureAwait(false)).Enabled
            && await requirement.IsRequiredAsync(userId, cancellationToken).ConfigureAwait(false))
        {
            throw new ForbiddenAccessException(DisableTwoFactorCommandHandler.RequiredCode, "The security policy of the tenant requires a second factor.");
        }

        credential.Revoke(clock.UtcNow);
        await audit.RecordAsync(new SecurityAuditRecord { EventType = SecurityAuditEvents.PasskeyRevoked, SubjectUserId = userId, MfaMethod = "webauthn" }, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return true;
    }
}
