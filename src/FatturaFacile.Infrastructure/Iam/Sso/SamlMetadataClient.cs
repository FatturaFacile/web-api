// <copyright file="SamlMetadataClient.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.Iam.Saml;

namespace FatturaFacile.Infrastructure.Iam.Sso;

/// <summary>
/// <see cref="ISamlMetadataClient"/> over HTTPS (see <see cref="SsoHttpHandlerFactory"/> for the connection guard).
/// </summary>
/// <param name="client">The HTTP client.</param>
public sealed class SamlMetadataClient(HttpClient client) : ISamlMetadataClient
{
    /// <inheritdoc/>
    public Task<string> FetchAsync(string url, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(url);
        return FetchCoreAsync(url, cancellationToken);
    }

    private async Task<string> FetchCoreAsync(string url, CancellationToken cancellationToken)
    {
        using var request = new HttpRequestMessage(HttpMethod.Get, SsoHttp.RequireHttps(url));
        var (status, body) = await SsoHttp.SendAsync(client, request, cancellationToken).ConfigureAwait(false);
        return status == 200
            ? body
            : throw new UpstreamFailureException(SsoHttp.UpstreamCode, $"The metadata endpoint answered {status.ToString(CultureInfo.InvariantCulture)}.");
    }
}
