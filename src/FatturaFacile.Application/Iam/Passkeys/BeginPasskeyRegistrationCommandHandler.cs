// <copyright file="BeginPasskeyRegistrationCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.Iam.Common;
using FatturaFacile.Domain.Iam;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Iam.Passkeys;

/// <summary>
/// Handles <see cref="BeginPasskeyRegistrationCommand"/>.
/// </summary>
/// <param name="currentUser">The signed-in user.</param>
/// <param name="accounts">The account gateway.</param>
/// <param name="credentials">The credential repository.</param>
/// <param name="passkeys">The WebAuthn service.</param>
public sealed class BeginPasskeyRegistrationCommandHandler(
    ICurrentUserService currentUser,
    IAccountGateway accounts,
    IRepository<WebAuthnCredential> credentials,
    IPasskeyService passkeys) : IRequestHandler<BeginPasskeyRegistrationCommand, PasskeyChallenge>
{
    /// <inheritdoc/>
    public Task<PasskeyChallenge> Handle(BeginPasskeyRegistrationCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(cancellationToken);
    }

    private async Task<PasskeyChallenge> HandleCoreAsync(CancellationToken cancellationToken)
    {
        var userId = currentUser.UserId ?? throw new UnauthenticatedException();
        var account = await accounts.FindByIdAsync(userId, cancellationToken).ConfigureAwait(false) ?? throw new UnauthenticatedException();
        var existing = await credentials.ListAsync(c => c.UserId == userId && c.RevokedAt == null, cancellationToken).ConfigureAwait(false);
        var user = new PasskeyUser(account.Id, account.Email, string.IsNullOrWhiteSpace(account.Name) ? account.Email : account.Name);
        return await passkeys.BeginRegistrationAsync(user, [.. existing.Select(c => c.CredentialId)], cancellationToken).ConfigureAwait(false);
    }
}
