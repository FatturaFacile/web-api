// <copyright file="StubSamlMetadataClient.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.Iam.Saml;

namespace FatturaFacile.IntegrationTests.Support;

/// <summary>
/// A SAML metadata download stand-in: URLs that contain "down" fail, the others answer <see cref="SsoSamples.IdpMetadata"/>.
/// </summary>
public sealed class StubSamlMetadataClient : ISamlMetadataClient
{
    public Task<string> FetchAsync(string url, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(url);
        if (url.Contains("down", StringComparison.Ordinal))
        {
            throw new UpstreamFailureException("sso_provider_unavailable", "The metadata endpoint could not be reached.");
        }

        var metadata = url.Contains("garbage", StringComparison.Ordinal) ? "<not-metadata/>" : SsoSamples.IdpMetadata;
        return Task.FromResult(metadata);
    }
}
