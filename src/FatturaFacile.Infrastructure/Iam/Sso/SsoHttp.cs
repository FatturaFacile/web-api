// <copyright file="SsoHttp.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Exceptions;

namespace FatturaFacile.Infrastructure.Iam.Sso;

/// <summary>
/// Shared plumbing of the identity provider clients: HTTPS only, failures reported as
/// <see cref="UpstreamFailureException"/> (502).
/// </summary>
internal static class SsoHttp
{
    /// <summary>The error code of an unreachable or misbehaving identity provider.</summary>
    public const string UpstreamCode = "sso_provider_unavailable";

    /// <summary>
    /// Validates that a URL is absolute HTTPS.
    /// </summary>
    /// <param name="url">The URL.</param>
    /// <returns>The parsed URI.</returns>
    /// <exception cref="UpstreamFailureException">The URL is not an absolute https URL.</exception>
    public static Uri RequireHttps(string url)
    {
        ArgumentNullException.ThrowIfNull(url);
        return Uri.TryCreate(url, UriKind.Absolute, out var uri) && string.Equals(uri.Scheme, Uri.UriSchemeHttps, StringComparison.Ordinal) && string.IsNullOrEmpty(uri.UserInfo)
            ? uri
            : throw new UpstreamFailureException(UpstreamCode, "The identity provider URL must be an absolute https URL.");
    }

    /// <summary>
    /// Sends a request and reads the body, mapping transport failures to <see cref="UpstreamFailureException"/>.
    /// </summary>
    /// <param name="client">The client.</param>
    /// <param name="request">The request.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The status code and the body.</returns>
    /// <exception cref="UpstreamFailureException">The provider could not be reached or did not answer in time.</exception>
    public static async Task<(int Status, string Body)> SendAsync(HttpClient client, HttpRequestMessage request, CancellationToken cancellationToken)
    {
        try
        {
            using var response = await client.SendAsync(request, cancellationToken).ConfigureAwait(false);
            var body = await response.Content.ReadAsStringAsync(cancellationToken).ConfigureAwait(false);
            return ((int)response.StatusCode, body);
        }
        catch (HttpRequestException exception)
        {
            throw new UpstreamFailureException("The identity provider could not be reached.", exception);
        }
        catch (TaskCanceledException exception) when (!cancellationToken.IsCancellationRequested)
        {
            throw new UpstreamFailureException("The identity provider did not answer in time.", exception);
        }
    }
}
