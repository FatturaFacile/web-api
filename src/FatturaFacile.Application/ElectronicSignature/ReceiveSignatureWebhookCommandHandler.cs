// <copyright file="ReceiveSignatureWebhookCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Security.Cryptography;
using System.Text;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.ElectronicSignature;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.ElectronicSignature;

/// <summary>
/// Handles <see cref="ReceiveSignatureWebhookCommand"/> (Laravel "SignatureWebhookController"). The callback names the envelope by the
/// identifier of the provider; the company is the one that owns the envelope. The credential is the HMAC-SHA256 of the body made with
/// the "webhook_secret" of the provider configuration of the envelope. A callback for an envelope the platform does not know is
/// accepted and ignored, so that a provider is not made to retry it. Only an open envelope is moved on; every callback is audited.
/// </summary>
/// <param name="crossTenant">The reader that looks across companies.</param>
/// <param name="envelopes">The envelopes of the company.</param>
/// <param name="configs">The provider configurations of the company.</param>
/// <param name="vault">The credential vault.</param>
/// <param name="store">The envelopes and recipients.</param>
/// <param name="audit">The audit trail.</param>
/// <param name="tenants">The company of the request.</param>
/// <param name="clock">The clock.</param>
public sealed class ReceiveSignatureWebhookCommandHandler(
    ICrossTenantReader<SignatureEnvelope> crossTenant,
    IRepository<SignatureEnvelope> envelopes,
    IRepository<SignatureProviderConfig> configs,
    SignatureCredentialVault vault,
    SigningStore store,
    SignatureAuditTrail audit,
    ITenantProvider tenants,
    TimeProvider clock)
    : IRequestHandler<ReceiveSignatureWebhookCommand, SignatureWebhookResultDto>
{
    /// <summary>The name, among the credentials of a provider configuration, of the secret that signs the callbacks.</summary>
    public const string SecretField = "webhook_secret";

    private const string Prefix = "sha256=";

    private static readonly SignatureWebhookResultDto Accepted = new() { Received = true };

    /// <inheritdoc/>
    public Task<SignatureWebhookResultDto> Handle(ReceiveSignatureWebhookCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static string EventAudit(string status) => status switch
    {
        SignatureEnvelopeStatuses.Completed => SignatureAuditEvents.EnvelopeCompleted,
        SignatureEnvelopeStatuses.Declined => SignatureAuditEvents.EnvelopeDeclined,
        SignatureEnvelopeStatuses.Expired => SignatureAuditEvents.EnvelopeExpired,
        _ => SignatureAuditEvents.EnvelopeCancelled,
    };

    private static bool IsSigned(ReadOnlySpan<byte> body, string? signature, string secret)
    {
        if (string.IsNullOrEmpty(signature) || string.IsNullOrEmpty(secret))
        {
            return false;
        }

        var hex = signature.Trim();
        if (hex.StartsWith(Prefix, StringComparison.OrdinalIgnoreCase))
        {
            hex = hex[Prefix.Length..];
        }

        if (hex.Length != 64 || !hex.All(char.IsAsciiHexDigit))
        {
            return false;
        }

        var expected = HMACSHA256.HashData(Encoding.UTF8.GetBytes(secret), body);
        return CryptographicOperations.FixedTimeEquals(expected, Convert.FromHexString(hex));
    }

    private async Task<SignatureWebhookResultDto> HandleCoreAsync(ReceiveSignatureWebhookCommand request, CancellationToken cancellationToken)
    {
        var provider = request.Provider?.Trim().ToLowerInvariant();
        if (provider is null || !SignatureProviders.All.Contains(provider, StringComparer.Ordinal) || string.Equals(provider, SignatureProviders.Native, StringComparison.Ordinal))
        {
            throw SignatureErrors.WebhookProviderUnknown();
        }

        var payload = SignatureWebhookPayload.Parse(request.Body) ?? throw SignatureErrors.WebhookPayloadInvalid();
        var found = await crossTenant.ListAsync(e => e.Provider == provider && e.ExternalId == payload.ExternalId, cancellationToken).ConfigureAwait(false);
        if (found.Count == 0 || found[0].TenantId is not { } tenantId)
        {
            return Accepted;
        }

        tenants.SetTenant(tenantId);
        var envelope = await envelopes.GetByIdAsync(found[0].Id, cancellationToken).ConfigureAwait(false);
        if (envelope is null)
        {
            return Accepted;
        }

        var secret = await SecretOfAsync(envelope, cancellationToken).ConfigureAwait(false);
        if (!IsSigned(request.Body.Span, request.Signature, secret))
        {
            throw SignatureErrors.WebhookUnauthorized();
        }

        await ApplyAsync(envelope, payload, request, cancellationToken).ConfigureAwait(false);
        return Accepted;
    }

    private async Task<string> SecretOfAsync(SignatureEnvelope envelope, CancellationToken cancellationToken)
    {
        if (envelope.ProviderConfigId is not { } configId)
        {
            return string.Empty;
        }

        var config = await configs.GetByIdAsync(configId, cancellationToken).ConfigureAwait(false);
        return config is null ? string.Empty : vault.Open(config.CredentialsProtected).GetValueOrDefault(SecretField, string.Empty);
    }

    private async Task ApplyAsync(SignatureEnvelope envelope, SignatureWebhookPayload payload, ReceiveSignatureWebhookCommand request, CancellationToken cancellationToken)
    {
        var target = payload.TargetStatus();
        var applied = target is not null && SignatureEnvelopeStatuses.IsOpen(envelope.Status);
        if (applied)
        {
            envelope.Status = target!;
            if (string.Equals(target, SignatureEnvelopeStatuses.Completed, StringComparison.Ordinal))
            {
                envelope.CompletedAt = clock.GetUtcNow().UtcDateTime;
            }
            else
            {
                await store.CancelOpenAsync(envelope.Id, cancellationToken).ConfigureAwait(false);
            }

            store.Update(envelope);
        }

        var actor = new SignatureAuditActor("provider", envelope.Provider, request.Ip, request.UserAgent);
        _ = await audit.RecordAsync(
            envelope.Id,
            SignatureAuditEvents.ProviderCallback,
            actor,
            new Dictionary<string, object?>(StringComparer.Ordinal) { ["provider"] = envelope.Provider, ["event"] = payload.Event, ["applied"] = applied },
            cancellationToken).ConfigureAwait(false);
        if (applied)
        {
            _ = await audit.RecordAsync(envelope.Id, EventAudit(target!), actor, new Dictionary<string, object?>(StringComparer.Ordinal) { ["source"] = "provider_callback" }, cancellationToken).ConfigureAwait(false);
        }
    }
}
