// <copyright file="CrmIntakeAuthenticator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text.Json;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Crm.LeadAdmin;
using FatturaFacile.Application.Ecommerce.Common;
using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.Iam.Common;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Crm.Intake;

/// <summary>Finds the source or the address of a public delivery, checks its credential and activates its company.</summary>
/// <param name="sources">The sources of every company.</param>
/// <param name="endpoints">The addresses of every company.</param>
/// <param name="protector">The secret protector.</param>
/// <param name="claims">The accepted deliveries.</param>
/// <param name="tenants">The tenant.</param>
/// <param name="clock">The clock.</param>
public sealed class CrmIntakeAuthenticator(
    ICrossTenantReader<CrmLeadSource> sources,
    ICrossTenantReader<CrmLeadWebhookEndpoint> endpoints,
    ISecretProtector protector,
    IWebhookClaimStore claims,
    ITenantProvider tenants,
    IDateTimeProvider clock)
{
    private const int ToleranceSeconds = 300;

    /// <summary>Finds an active source and activates its company.</summary>
    /// <param name="sourceId">The source.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The active source.</returns>
    /// <exception cref="EntityNotFoundException">Nothing active answers to it.</exception>
    public async Task<CrmLeadSource> SourceAsync(Guid sourceId, CancellationToken cancellationToken)
    {
        var found = await sources.ListAsync(s => s.Id == sourceId && s.IsActive && s.DeletedAt == null, cancellationToken).ConfigureAwait(false);
        var source = found.Count == 0 || found[0].TenantId is null ? throw EntityNotFoundException.For(nameof(CrmLeadSource), sourceId) : found[0];
        tenants.SetTenant(source.TenantId);
        return source;
    }

    /// <summary>Finds an active web-to-lead address and activates its company.</summary>
    /// <param name="token">The token of the address.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The address.</returns>
    /// <exception cref="EntityNotFoundException">Nothing active answers to it.</exception>
    public async Task<CrmLeadWebhookEndpoint> EndpointAsync(string token, CancellationToken cancellationToken)
    {
        var found = await endpoints.ListAsync(e => e.Token == token && e.IsActive && e.DeletedAt == null, cancellationToken).ConfigureAwait(false);
        var endpoint = found.Count == 0 || found[0].TenantId is null ? throw EntityNotFoundException.For(nameof(CrmLeadWebhookEndpoint), Guid.Empty) : found[0];
        tenants.SetTenant(endpoint.TenantId);
        return endpoint;
    }

    /// <summary>Checks the credential of a delivery to a source.</summary>
    /// <param name="source">The source.</param>
    /// <param name="call">The delivery.</param>
    /// <param name="allowApiKey">Whether a browser API key is accepted.</param>
    /// <returns>The signature that identifies the delivery, or null for an API key.</returns>
    /// <exception cref="UnauthenticatedException">The credential is not accepted.</exception>
    public string? Authenticate(CrmLeadSource source, CrmIntakeCall call, bool allowApiKey)
    {
        ArgumentNullException.ThrowIfNull(source);
        ArgumentNullException.ThrowIfNull(call);
        var secret = string.IsNullOrEmpty(source.WebhookSecret) ? null : protector.Unprotect(source.WebhookSecret);
        if (secret is not null)
        {
            if (call.Header("X-Signature") is { } signature)
            {
                var timestamp = call.Header("X-Timestamp");
                var fresh = long.TryParse(timestamp, NumberStyles.Integer, CultureInfo.InvariantCulture, out var seconds)
                    && Math.Abs(new DateTimeOffset(DateTime.SpecifyKind(clock.UtcNow, DateTimeKind.Utc)).ToUnixTimeSeconds() - seconds) <= ToleranceSeconds;
                return fresh && CrmIntakeSignature.Valid(secret, $"{timestamp}.{call.Body}", signature, "sha256=") ? signature : throw Refused();
            }

            if (string.Equals(source.Type, CrmLeadSourceTypes.MetaLeadAds, StringComparison.Ordinal) && call.Header("X-Hub-Signature-256") is { } meta)
            {
                return CrmIntakeSignature.Valid(secret, call.Body, meta, "sha256=") ? meta : throw Refused();
            }

            if (string.Equals(source.Type, CrmLeadSourceTypes.LinkedInLeadGen, StringComparison.Ordinal) && call.Header("X-LI-Signature") is { } linked)
            {
                return CrmIntakeSignature.Valid(secret, call.Body, linked, "hmacsha256=") ? linked : throw Refused();
            }
        }

        return allowApiKey && source.ApiKeyHash is not null && BrowserAllowed(source, call) ? null : throw Refused();
    }

    /// <summary>Checks the credential of a delivery to a web-to-lead address.</summary>
    /// <param name="endpoint">The address.</param>
    /// <param name="call">The delivery.</param>
    /// <returns>The signature that identifies the delivery, or null for a shared secret.</returns>
    /// <exception cref="UnauthenticatedException">The credential is not accepted.</exception>
    public string? Authenticate(CrmLeadWebhookEndpoint endpoint, CrmIntakeCall call)
    {
        ArgumentNullException.ThrowIfNull(endpoint);
        ArgumentNullException.ThrowIfNull(call);
        var secret = protector.Unprotect(endpoint.Secret);
        if ((call.Header("X-Webhook-Signature") ?? call.Header("X-Hub-Signature-256")) is { } signature)
        {
            return CrmIntakeSignature.Valid(secret, call.Body, signature, "sha256=") ? signature : throw Refused();
        }

        var bearer = call.Header("Authorization") is { } header && header.StartsWith("Bearer ", StringComparison.OrdinalIgnoreCase) ? header[7..] : null;
        return CrmIntakeSignature.Same(secret, call.Header("X-Webhook-Secret") ?? bearer) ? null : throw Refused();
    }

    /// <summary>Refuses a signed delivery that was already accepted.</summary>
    /// <param name="scope">The source or address.</param>
    /// <param name="signature">The signature.</param>
    /// <param name="externalId">The identifier of the sender; with one, repeats are answered by the deduplication.</param>
    /// <exception cref="ConflictException">The delivery was already received.</exception>
    public void Claim(Guid scope, string? signature, string? externalId)
    {
        if (signature is not null && externalId is null && !claims.TryClaim($"crm-lead:{scope:N}:{signature}", TimeSpan.FromSeconds(ToleranceSeconds * 2)))
        {
            throw new ConflictException("crm_webhook_replayed", "This delivery has already been received.");
        }
    }

    /// <summary>Answers the subscription check of an advertising platform.</summary>
    /// <param name="source">The source.</param>
    /// <param name="check">The check, whose token must be the API key of the source.</param>
    /// <returns>The value to echo.</returns>
    /// <exception cref="UnauthenticatedException">The check is not accepted.</exception>
    public static string Subscribe(CrmLeadSource source, CrmSubscriptionCheck check)
    {
        ArgumentNullException.ThrowIfNull(source);
        ArgumentNullException.ThrowIfNull(check);
        var accepted = string.Equals(source.Type, CrmLeadSourceTypes.MetaLeadAds, StringComparison.Ordinal)
            && source.ApiKeyHash is not null
            && check.Token is not null
            && CrmIntakeSignature.Same(source.ApiKeyHash, CrmSecretFactory.Hash(check.Token));
        return Echo(check, accepted);
    }

    /// <summary>Answers the subscription check of a web-to-lead address.</summary>
    /// <param name="endpoint">The address.</param>
    /// <param name="check">The check, whose token must be the secret.</param>
    /// <returns>The value to echo.</returns>
    /// <exception cref="UnauthenticatedException">The check is not accepted.</exception>
    public string Subscribe(CrmLeadWebhookEndpoint endpoint, CrmSubscriptionCheck check)
    {
        ArgumentNullException.ThrowIfNull(endpoint);
        ArgumentNullException.ThrowIfNull(check);
        return Echo(check, CrmIntakeSignature.Same(protector.Unprotect(endpoint.Secret), check.Token));
    }

    private static string Echo(CrmSubscriptionCheck check, bool accepted) =>
        accepted && string.Equals(check.Mode, "subscribe", StringComparison.Ordinal) && !string.IsNullOrEmpty(check.Challenge)
            ? check.Challenge
            : throw Refused();

    private static UnauthenticatedException Refused() => new("crm_webhook_unauthorized", "Invalid webhook credentials.");

    private static bool BrowserAllowed(CrmLeadSource source, CrmIntakeCall call)
    {
        var fields = CrmIntakeBody.Parse(call);
        if (fields.TryGetValue("_hp", out var trap) && CrmIntakeBody.Text(trap) is not null)
        {
            return false;
        }

        var key = call.Header("X-Api-Key") ?? (fields.TryGetValue("_api_key", out var value) ? CrmIntakeBody.Text(value) : null);
        var origin = call.Header("Origin");
        if (key is null || origin is null || string.IsNullOrEmpty(source.AllowedOrigins))
        {
            return false;
        }

        var origins = JsonSerializer.Deserialize<List<string>>(source.AllowedOrigins) ?? [];
        return origins.Exists(o => string.Equals(o, origin, StringComparison.OrdinalIgnoreCase))
            && CrmIntakeSignature.Same(source.ApiKeyHash!, CrmSecretFactory.Hash(key));
    }
}
