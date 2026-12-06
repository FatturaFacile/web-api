// <copyright file="OidcTokenClient.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.Iam.Sso;
using FatturaFacile.Domain.Exceptions;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;

namespace FatturaFacile.Infrastructure.Iam.Sso;

/// <summary>
/// <see cref="IOidcTokenClient"/> over HTTP: redeems the code (client secret post or basic authentication, PKCE) and
/// validates the ID token with Microsoft.IdentityModel against the keys published at the JWKS URI. Only asymmetric
/// algorithms are accepted; issuer, audience, lifetime and nonce are enforced and an unverified e-mail is refused.
/// </summary>
/// <param name="client">The HTTP client (see <see cref="SsoHttpHandlerFactory"/> for the connection guard).</param>
public sealed class OidcTokenClient(HttpClient client) : IOidcTokenClient
{
    /// <summary>The error code of an answer that cannot be trusted.</summary>
    public const string InvalidTokenCode = "sso_invalid_token";

    private static readonly string[] AsymmetricAlgorithms = ["RS256", "RS384", "RS512", "PS256", "PS384", "PS512", "ES256", "ES384", "ES512"];

    /// <inheritdoc/>
    public Task<SsoIdentity> ExchangeAsync(OidcExchangeRequest request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return ExchangeCoreAsync(request, cancellationToken);
    }

    private static BadRequestException Invalid(string reason) => new(InvalidTokenCode, "The identity provider answer is not valid: " + reason + ".");

    private static HttpRequestMessage TokenRequest(OidcExchangeRequest exchange)
    {
        var form = new Dictionary<string, string>(StringComparer.Ordinal)
        {
            ["grant_type"] = "authorization_code",
            ["code"] = exchange.Code,
            ["redirect_uri"] = exchange.RedirectUri,
            ["client_id"] = exchange.ClientId,
        };
        if (!string.IsNullOrEmpty(exchange.CodeVerifier))
        {
            form["code_verifier"] = exchange.CodeVerifier;
        }

        var request = new HttpRequestMessage(HttpMethod.Post, SsoHttp.RequireHttps(exchange.TokenEndpoint));
        if (string.Equals(exchange.AuthMethod, "client_secret_basic", StringComparison.Ordinal))
        {
            var credentials = Uri.EscapeDataString(exchange.ClientId) + ":" + Uri.EscapeDataString(exchange.ClientSecret);
            request.Headers.Authorization = new AuthenticationHeaderValue("Basic", Convert.ToBase64String(Encoding.UTF8.GetBytes(credentials)));
        }
        else
        {
            form["client_secret"] = exchange.ClientSecret;
        }

        request.Content = new FormUrlEncodedContent(form);
        return request;
    }

    private static string ReadIdToken(string body)
    {
        try
        {
            using var document = JsonDocument.Parse(body);
            return document.RootElement.TryGetProperty("id_token", out var token) && token.ValueKind == JsonValueKind.String && token.GetString() is { Length: > 0 } text
                ? text
                : throw Invalid("the id_token is missing");
        }
        catch (JsonException)
        {
            throw Invalid("the token response is not JSON");
        }
    }

    private static SsoIdentity ToIdentity(TokenValidationResult result, OidcExchangeRequest exchange)
    {
        var identity = result.ClaimsIdentity;
        if (!string.Equals(identity.FindFirst("nonce")?.Value, exchange.ExpectedNonce, StringComparison.Ordinal))
        {
            throw Invalid("the nonce does not match");
        }

        var email = identity.FindFirst("email")?.Value;
        if (string.IsNullOrWhiteSpace(email))
        {
            throw Invalid("the e-mail claim is missing");
        }

        if (string.Equals(identity.FindFirst("email_verified")?.Value, "false", StringComparison.OrdinalIgnoreCase))
        {
            throw Invalid("the e-mail address is not verified");
        }

        IReadOnlyList<string> roles = string.IsNullOrWhiteSpace(exchange.RoleClaim)
            ? []
            : [.. identity.FindAll(exchange.RoleClaim).Select(c => c.Value)];
        return new SsoIdentity(email.Trim(), identity.FindFirst("name")?.Value, roles);
    }

    private async Task<SsoIdentity> ExchangeCoreAsync(OidcExchangeRequest exchange, CancellationToken cancellationToken)
    {
        using var tokenRequest = TokenRequest(exchange);
        var (status, body) = await SsoHttp.SendAsync(client, tokenRequest, cancellationToken).ConfigureAwait(false);
        if (status is >= 500)
        {
            throw new UpstreamFailureException(SsoHttp.UpstreamCode, $"The token endpoint answered {status.ToString(CultureInfo.InvariantCulture)}.");
        }

        if (status != 200)
        {
            throw new BusinessRuleViolationException("sso_code_rejected", "The identity provider rejected the authorization code.");
        }

        var idToken = ReadIdToken(body);
        using var keysRequest = new HttpRequestMessage(HttpMethod.Get, SsoHttp.RequireHttps(exchange.JwksUri));
        var (keysStatus, keysBody) = await SsoHttp.SendAsync(client, keysRequest, cancellationToken).ConfigureAwait(false);
        if (keysStatus != 200)
        {
            throw new UpstreamFailureException(SsoHttp.UpstreamCode, $"The signing keys endpoint answered {keysStatus.ToString(CultureInfo.InvariantCulture)}.");
        }

        JsonWebKeySet keys;
        try
        {
            keys = new JsonWebKeySet(keysBody);
        }
        catch (Exception exception) when (exception is ArgumentException or JsonException)
        {
            throw Invalid("the signing keys are not valid");
        }

        var parameters = new TokenValidationParameters
        {
            ValidIssuers = [exchange.Issuer, exchange.Issuer.TrimEnd('/')],
            ValidAudience = exchange.ClientId,
            IssuerSigningKeys = keys.GetSigningKeys(),
            ValidAlgorithms = AsymmetricAlgorithms,
            RequireSignedTokens = true,
            RequireExpirationTime = true,
            ValidateLifetime = true,
            ClockSkew = TimeSpan.FromMinutes(2),
        };
        var result = await new JsonWebTokenHandler().ValidateTokenAsync(idToken, parameters).ConfigureAwait(false);
        return result.IsValid
            ? ToIdentity(result, exchange)
            : throw Invalid("the ID token is rejected (" + (result.Exception?.GetType().Name ?? "invalid") + ")");
    }
}
