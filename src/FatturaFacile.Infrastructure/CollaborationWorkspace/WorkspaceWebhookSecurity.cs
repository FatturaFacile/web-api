// <copyright file="WorkspaceWebhookSecurity.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Security.Cryptography;
using System.Text;
using FatturaFacile.Application.CollaborationWorkspace;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;

namespace FatturaFacile.Infrastructure.CollaborationWorkspace;

/// <summary>The Slack request signature and the Bot Framework bearer token.</summary>
/// <param name="http">The provider calls.</param>
/// <param name="options">The settings.</param>
/// <param name="cache">The signing keys and the seen events.</param>
/// <param name="clock">The clock.</param>
public sealed class WorkspaceWebhookSecurity(
    WorkspaceProviderHttp http,
    IOptions<CollaborationWorkspaceOptions> options,
    IMemoryCache cache,
    TimeProvider clock) : IWorkspaceWebhookSecurity
{
    private const int ReplayWindowSeconds = 300;

    private const string KeysCacheKey = "collaboration:bot-keys";

    /// <inheritdoc/>
    public bool VerifySlack(string? signature, string? timestamp, ReadOnlySpan<byte> body)
    {
        var secret = options.Value.Slack.SigningSecret;
        if (string.IsNullOrWhiteSpace(secret)
            || string.IsNullOrEmpty(signature)
            || !long.TryParse(timestamp, NumberStyles.None, CultureInfo.InvariantCulture, out var seconds)
            || Math.Abs(clock.GetUtcNow().ToUnixTimeSeconds() - seconds) > ReplayWindowSeconds)
        {
            return false;
        }

        using var hmac = IncrementalHash.CreateHMAC(HashAlgorithmName.SHA256, Encoding.UTF8.GetBytes(secret));
        hmac.AppendData(Encoding.ASCII.GetBytes("v0:" + timestamp + ":"));
        hmac.AppendData(body);
        var expected = "v0=" + Convert.ToHexStringLower(hmac.GetHashAndReset());
        return CryptographicOperations.FixedTimeEquals(Encoding.UTF8.GetBytes(expected), Encoding.UTF8.GetBytes(signature));
    }

    /// <inheritdoc/>
    public async Task<bool> VerifyTeamsAsync(string? authorization, string? serviceUrl, CancellationToken cancellationToken)
    {
        var app = options.Value.Teams;
        const string scheme = "Bearer ";
        if (string.IsNullOrWhiteSpace(app.ClientId) || authorization?.StartsWith(scheme, StringComparison.Ordinal) != true)
        {
            return false;
        }

        if (await KeysAsync(cancellationToken).ConfigureAwait(false) is not { } keys)
        {
            return false;
        }

        var result = await new JsonWebTokenHandler().ValidateTokenAsync(authorization[scheme.Length..].Trim(), new TokenValidationParameters
        {
            ValidIssuer = app.BotIssuer,
            ValidAudience = app.ClientId,
            IssuerSigningKeys = keys.GetSigningKeys(),
            ClockSkew = TimeSpan.FromSeconds(ReplayWindowSeconds),
        }).ConfigureAwait(false);

        // The activity may only name the service address the token was issued for.
        return result.IsValid
            && result.Claims.TryGetValue("serviceurl", out var claim)
            && claim is string vouched
            && string.Equals(vouched.TrimEnd('/'), serviceUrl?.TrimEnd('/'), StringComparison.OrdinalIgnoreCase);
    }

    /// <inheritdoc/>
    public bool FirstSight(string eventId)
    {
        var key = "collaboration:slack-event:" + eventId;
        if (cache.TryGetValue(key, out _))
        {
            return false;
        }

        _ = cache.Set(key, value: true, TimeSpan.FromMinutes(10));
        return true;
    }

    private async Task<JsonWebKeySet?> KeysAsync(CancellationToken cancellationToken)
    {
        if (cache.TryGetValue(KeysCacheKey, out JsonWebKeySet? cached))
        {
            return cached;
        }

        var (status, metadata) = await http.ReadAsync(options.Value.Teams.BotOpenIdMetadataUrl, bearer: null, cancellationToken).ConfigureAwait(false);
        if (status != 200
            || !Uri.TryCreate(WorkspaceProviderHttp.Text(metadata, "jwks_uri"), UriKind.Absolute, out var address)
            || !string.Equals(address.Scheme, Uri.UriSchemeHttps, StringComparison.Ordinal))
        {
            return null;
        }

        var (keyStatus, body) = await http.ReadAsync(address, bearer: null, cancellationToken).ConfigureAwait(false);
        if (keyStatus != 200 || body.ValueKind != System.Text.Json.JsonValueKind.Object)
        {
            return null;
        }

        var keys = new JsonWebKeySet(body.GetRawText());
        _ = cache.Set(KeysCacheKey, keys, TimeSpan.FromHours(24));
        return keys;
    }
}
