// <copyright file="PkceAuthorizeResult.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Iam.Challenge;

namespace FatturaFacile.Application.Mobile.Auth;

/// <summary>
/// The answer of the first step of the PKCE flow: an authorization code, or the second factor challenge of the account.
/// </summary>
/// <param name="Code">The authorization code, empty when a challenge is returned instead.</param>
/// <param name="ExpiresIn">How long the code can be redeemed, in seconds.</param>
/// <param name="Challenge">The second factor challenge, when the account has to answer it first.</param>
public sealed record PkceAuthorizeResult(string? Code, int ExpiresIn, LoginChallengeResult? Challenge = null)
{
    /// <summary>Gets a value indicating whether the account must answer a second factor challenge instead of receiving a code.</summary>
    public bool IsChallenge => Challenge is not null;
}
