// <copyright file="OidcDiscoveryClient.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text.Json;
using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.Iam.Sso;

namespace FatturaFacile.Infrastructure.Iam.Sso;

/// <summary>
/// <see cref="IOidcDiscoveryClient"/> over HTTP: reads "{issuer}/.well-known/openid-configuration" and requires the
/// published issuer to match and every endpoint to be HTTPS.
/// </summary>
/// <param name="client">The HTTP client (see <see cref="SsoHttpHandlerFactory"/> for the connection guard).</param>
public sealed class OidcDiscoveryClient(HttpClient client) : IOidcDiscoveryClient
{
    private const string IssuerField = "issuer";

    /// <inheritdoc/>
    public Task<OidcDiscoveryDocument> DiscoverAsync(string issuer, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(issuer);
        return DiscoverCoreAsync(issuer, cancellationToken);
    }

    private static UpstreamFailureException Invalid(string reason) =>
        new(SsoHttp.UpstreamCode, "The discovery document is not valid: " + reason + ".");

    private static string Required(JsonElement root, string name) =>
        Optional(root, name) ?? throw Invalid(name + " is missing");

    private static string? Optional(JsonElement root, string name)
    {
        if (!root.TryGetProperty(name, out var value) || value.ValueKind != JsonValueKind.String || value.GetString() is not { Length: > 0 } text)
        {
            return null;
        }

        _ = SsoHttp.RequireHttps(text);
        return text;
    }

    private async Task<OidcDiscoveryDocument> DiscoverCoreAsync(string issuer, CancellationToken cancellationToken)
    {
        var baseUri = SsoHttp.RequireHttps(issuer);
        var address = new Uri(baseUri.AbsoluteUri.TrimEnd('/') + "/.well-known/openid-configuration");
        using var request = new HttpRequestMessage(HttpMethod.Get, address);
        var (status, body) = await SsoHttp.SendAsync(client, request, cancellationToken).ConfigureAwait(false);
        if (status != 200)
        {
            throw new UpstreamFailureException(SsoHttp.UpstreamCode, $"The discovery endpoint answered {status.ToString(CultureInfo.InvariantCulture)}.");
        }

        try
        {
            using var document = JsonDocument.Parse(body);
            var root = document.RootElement;
            var published = Required(root, IssuerField);
            return string.Equals(published.TrimEnd('/'), issuer.TrimEnd('/'), StringComparison.Ordinal)
                ? new OidcDiscoveryDocument(published, Required(root, "authorization_endpoint"), Required(root, "token_endpoint"), Required(root, "jwks_uri"), Optional(root, "end_session_endpoint"))
                : throw Invalid("the issuer does not match");
        }
        catch (JsonException exception)
        {
            throw new UpstreamFailureException("The discovery document is not valid JSON.", exception);
        }
    }
}
