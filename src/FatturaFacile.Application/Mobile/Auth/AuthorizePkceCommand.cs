// <copyright file="AuthorizePkceCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Mobile.Auth;

/// <summary>
/// Step 1 of the authorization code and PKCE (S256) flow of the native app: checks the credentials as the login does and
/// returns a single-use authorization code, or the second factor challenge for the accounts that have one (Laravel
/// "MobileAuthController@authorizeRequest").
/// </summary>
/// <param name="Email">The e-mail address of the account.</param>
/// <param name="Password">The password.</param>
/// <param name="CodeChallenge">The S256 code challenge of the client.</param>
/// <param name="CodeChallengeMethod">The challenge method; only "S256" is accepted.</param>
/// <param name="TrustedDeviceToken">The token of a trusted device, which skips the second factor.</param>
public sealed record AuthorizePkceCommand(string? Email, string? Password, string? CodeChallenge, string? CodeChallengeMethod, string? TrustedDeviceToken = null)
    : ICommand<PkceAuthorizeResult>;
