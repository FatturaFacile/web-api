// <copyright file="IImpersonationTokenIssuer.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Iam.Impersonation;

/// <summary>Issues the access token of an impersonation; no refresh token exists, so it cannot be extended.</summary>
public interface IImpersonationTokenIssuer
{
    /// <summary>Issues the token.</summary>
    /// <param name="ticket">The content.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The bearer access token.</returns>
    public Task<string> IssueAsync(ImpersonationTicket ticket, CancellationToken cancellationToken);
}
