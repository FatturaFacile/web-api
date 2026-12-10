// <copyright file="IMobileCredentialGateway.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Mobile.Common;

/// <summary>
/// Checks the credentials of a user for the PKCE sign-in of the mobile app, with the lockout of the account applied (a wrong
/// password counts as a failed attempt).
/// </summary>
public interface IMobileCredentialGateway
{
    /// <summary>Checks the credentials.</summary>
    /// <param name="email">The e-mail address of the account.</param>
    /// <param name="password">The password.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The verdict, with the account and its tenant when the credentials are right.</returns>
    public Task<MobileCredentialResult> VerifyAsync(string email, string password, CancellationToken cancellationToken);
}
