// <copyright file="ISamlMetadataClient.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Iam.Saml;

/// <summary>
/// Downloads the metadata document of a SAML identity provider. Implementations throw
/// <see cref="Exceptions.UpstreamFailureException"/> when the document cannot be read.
/// </summary>
public interface ISamlMetadataClient
{
    /// <summary>
    /// Downloads a metadata document.
    /// </summary>
    /// <param name="url">The HTTPS metadata URL.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The XML text.</returns>
    public Task<string> FetchAsync(string url, CancellationToken cancellationToken);
}
