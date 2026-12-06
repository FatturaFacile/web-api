// <copyright file="ISamlServiceProviderUrls.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Iam.Saml;

/// <summary>
/// Builds the public SAML endpoints of this service (the host is known only to the hosting layer).
/// </summary>
public interface ISamlServiceProviderUrls
{
    /// <summary>
    /// Builds the endpoints of a tenant.
    /// </summary>
    /// <param name="tenantId">The tenant.</param>
    /// <returns>The endpoints.</returns>
    public SamlServiceProviderUrls For(Guid tenantId);
}
