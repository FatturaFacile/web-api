// <copyright file="ISsoDomainDirectory.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Iam.Sso;

/// <summary>
/// Finds, across tenants, the enabled provider that serves an e-mail domain (the lookup of an anonymous visitor who
/// has not chosen a tenant yet).
/// </summary>
public interface ISsoDomainDirectory
{
    /// <summary>
    /// Finds the provider of a domain.
    /// </summary>
    /// <param name="domain">The lower-case domain.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The option, or <see langword="null"/> when no enabled provider serves the domain.</returns>
    public Task<SsoDiscoveryDto?> FindAsync(string domain, CancellationToken cancellationToken);
}
