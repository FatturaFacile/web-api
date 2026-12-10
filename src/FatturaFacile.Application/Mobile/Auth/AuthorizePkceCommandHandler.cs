// <copyright file="AuthorizePkceCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.Iam.Challenge;
using FatturaFacile.Application.Mobile.Common;
using MediatR;
using Microsoft.Extensions.Options;

namespace FatturaFacile.Application.Mobile.Auth;

/// <summary>
/// Handles <see cref="AuthorizePkceCommand"/>: the credentials go through the second factor handshake of the login and then through
/// the lockout-aware check, so the app is never easier to get into than the web app. The access token is not issued here: it is
/// issued when the code is redeemed, to the client that proves the PKCE verifier.
/// </summary>
/// <param name="sender">The mediator, to begin the second factor handshake of the login.</param>
/// <param name="credentials">The credential check.</param>
/// <param name="store">The store of the authorization codes.</param>
/// <param name="options">The mobile settings.</param>
public sealed class AuthorizePkceCommandHandler(ISender sender, IMobileCredentialGateway credentials, IPkceCodeStore store, IOptions<MobileOptions> options)
    : IRequestHandler<AuthorizePkceCommand, PkceAuthorizeResult>
{
    /// <summary>The code of the problem of wrong credentials.</summary>
    public const string InvalidCredentialsCode = "invalid_credentials";

    /// <summary>The code of the problem of a locked account.</summary>
    public const string AccountLockedCode = "account_locked";

    /// <summary>The code of the problem of a deactivated account or of an unverified e-mail address.</summary>
    public const string AccountNotAllowedCode = "account_not_allowed";

    /// <inheritdoc/>
    public Task<PkceAuthorizeResult> Handle(AuthorizePkceCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static string NewCode() => Convert.ToBase64String(System.Security.Cryptography.RandomNumberGenerator.GetBytes(48)).Replace('+', '-').Replace('/', '_').TrimEnd('=');

    private static UnauthenticatedException? Refusal(MobileCredentialStatus status) => status switch
    {
        MobileCredentialStatus.Verified => null,
        MobileCredentialStatus.Invalid => new UnauthenticatedException(InvalidCredentialsCode, "These credentials do not match our records."),
        MobileCredentialStatus.LockedOut => new UnauthenticatedException(AccountLockedCode, "The account is locked after too many failed attempts."),
        MobileCredentialStatus.NotAllowed => new UnauthenticatedException(AccountNotAllowedCode, "The account is not active or its e-mail address is not verified."),
        _ => new UnauthenticatedException(InvalidCredentialsCode, "These credentials do not match our records."),
    };

    private async Task<PkceAuthorizeResult> HandleCoreAsync(AuthorizePkceCommand request, CancellationToken cancellationToken)
    {
        var ttl = options.Value.PkceCodeTtlSeconds;
        var challenge = await sender.Send(new BeginLoginChallengeCommand(request.Email!, request.Password!, UseCookies: false, request.TrustedDeviceToken), cancellationToken).ConfigureAwait(false);
        if (challenge is not null)
        {
            return new PkceAuthorizeResult(Code: null, ttl, challenge);
        }

        var verdict = await credentials.VerifyAsync(request.Email!, request.Password!, cancellationToken).ConfigureAwait(false);
        if (Refusal(verdict.Status) is { } refusal)
        {
            throw refusal;
        }

        var code = NewCode();
        await store.SaveAsync(PkceChallenge.HashCode(code), new PkceGrant(verdict.UserId!.Value, verdict.TenantId, request.CodeChallenge!), TimeSpan.FromSeconds(ttl), cancellationToken).ConfigureAwait(false);
        return new PkceAuthorizeResult(code, ttl);
    }
}
