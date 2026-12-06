// <copyright file="IPortalAddressDirectory.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Crm.Portal;

/// <summary>
/// Checks the portal slugs and custom domains, which are unique across all tenants (Laravel "Rule::unique" on
/// "portal_settings").
/// </summary>
public interface IPortalAddressDirectory
{
    /// <summary>
    /// Determines whether a portal of another tenant already uses a slug.
    /// </summary>
    /// <param name="slug">The lower case slug.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns><see langword="true"/> when the slug is taken.</returns>
    public Task<bool> IsSlugTakenAsync(string slug, CancellationToken cancellationToken);

    /// <summary>
    /// Determines whether a portal of another tenant already uses a custom domain.
    /// </summary>
    /// <param name="domain">The lower case domain.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns><see langword="true"/> when the domain is taken.</returns>
    public Task<bool> IsDomainTakenAsync(string domain, CancellationToken cancellationToken);
}
