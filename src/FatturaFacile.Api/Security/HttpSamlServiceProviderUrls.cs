// <copyright file="HttpSamlServiceProviderUrls.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Iam.Saml;

namespace FatturaFacile.Api.Security;

/// <summary>
/// <see cref="ISamlServiceProviderUrls"/> built from the scheme and host of the current request (the forwarded
/// headers middleware makes them the public ones behind a trusted proxy).
/// </summary>
/// <param name="accessor">The HTTP context accessor.</param>
public sealed class HttpSamlServiceProviderUrls(IHttpContextAccessor accessor) : ISamlServiceProviderUrls
{
    /// <inheritdoc/>
    public SamlServiceProviderUrls For(Guid tenantId)
    {
        var request = accessor.HttpContext?.Request ?? throw new InvalidOperationException("The SAML endpoints need an HTTP request.");
        var root = $"{request.Scheme}://{request.Host}/api/v1/auth/saml/{tenantId:D}";
        return new SamlServiceProviderUrls(root + "/metadata", root + "/acs", root + "/slo", root + "/metadata");
    }
}
