// <copyright file="RegisterPasskeyCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.Iam.Audit;
using FatturaFacile.Application.Iam.TwoFactor;
using FatturaFacile.Domain.Iam;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Iam.Passkeys;

/// <summary>
/// Handles <see cref="RegisterPasskeyCommand"/>. The first passkey of a user without any recovery code also issues
/// recovery codes, so that losing the authenticator never locks the account.
/// </summary>
/// <param name="currentUser">The signed-in user.</param>
/// <param name="credentials">The credential repository.</param>
/// <param name="passkeys">The WebAuthn service.</param>
/// <param name="twoFactor">The second factor gateway.</param>
/// <param name="audit">The audit writer.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class RegisterPasskeyCommandHandler(
    ICurrentUserService currentUser,
    IRepository<WebAuthnCredential> credentials,
    IPasskeyService passkeys,
    ITwoFactorGateway twoFactor,
    ISecurityAuditWriter audit,
    IUnitOfWork unitOfWork) : IRequestHandler<RegisterPasskeyCommand, RegisteredPasskeyDto>
{
    /// <inheritdoc/>
    public Task<RegisteredPasskeyDto> Handle(RegisterPasskeyCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<RegisteredPasskeyDto> HandleCoreAsync(RegisterPasskeyCommand request, CancellationToken cancellationToken)
    {
        var userId = currentUser.UserId ?? throw new UnauthenticatedException();
        var registration = await passkeys.FinishRegistrationAsync(userId, request.CeremonyId!.Value, request.Credential, cancellationToken).ConfigureAwait(false)
            ?? throw RequestValidationException.ForField("credential", "The passkey could not be verified.");
        if (await credentials.AnyAsync(c => c.CredentialId == registration.CredentialId, cancellationToken).ConfigureAwait(false))
        {
            throw RequestValidationException.ForField("credential", "This passkey is already registered.");
        }

        var activeBefore = await credentials.CountAsync(c => c.UserId == userId && c.RevokedAt == null, cancellationToken).ConfigureAwait(false);
        var credential = new WebAuthnCredential(userId, registration.CredentialId, registration.PublicKey, request.Name!);
        credential.Describe(registration.SignCount, registration.Aaguid);
        await credentials.AddAsync(credential, cancellationToken).ConfigureAwait(false);

        IReadOnlyList<string>? recoveryCodes = null;
        if (activeBefore == 0 && (await twoFactor.GetStateAsync(userId, cancellationToken).ConfigureAwait(false)).RecoveryCodesRemaining == 0)
        {
            recoveryCodes = await twoFactor.RegenerateRecoveryCodesAsync(userId, cancellationToken).ConfigureAwait(false);
        }

        await audit.RecordAsync(new SecurityAuditRecord { EventType = SecurityAuditEvents.PasskeyRegistered, SubjectUserId = userId, MfaMethod = "webauthn" }, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return new RegisteredPasskeyDto(credential.Id, credential.Name, credential.Aaguid, credential.CreatedAt, credential.LastUsedAt, recoveryCodes);
    }
}
