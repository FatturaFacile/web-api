// <copyright file="IMobileTokenIssuer.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Mobile.Common;

/// <summary>
/// Issues the bearer tokens of the API to the mobile app after the PKCE code was redeemed, as the Identity "/login" endpoint
/// does after the password check.
/// </summary>
public interface IMobileTokenIssuer
{
    /// <summary>Issues the access and refresh tokens of an account and opens its server-side session.</summary>
    /// <param name="userId">The account.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The tokens, or <see langword="null"/> when the account does not exist.</returns>
    public Task<MobileAccessToken?> IssueAsync(Guid userId, CancellationToken cancellationToken);
}
