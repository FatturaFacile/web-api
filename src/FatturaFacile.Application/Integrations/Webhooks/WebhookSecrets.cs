// <copyright file="WebhookSecrets.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Security.Cryptography;
using FatturaFacile.Application.Iam.Common;
using FatturaFacile.Domain.Integrations;

namespace FatturaFacile.Application.Integrations.Webhooks;

/// <summary>Creates, protects and reveals the signing secrets.</summary>
/// <param name="protector">The secret protector.</param>
/// <param name="time">The clock.</param>
public sealed class WebhookSecrets(ISecretProtector protector, TimeProvider time)
{
    private const int Length = 40;

    private const int HintLength = 4;

    private const string Alphabet = "abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789";

    /// <summary>Gives an endpoint a new secret, keeping the current one for the overlap.</summary>
    /// <param name="endpoint">The endpoint.</param>
    /// <param name="overlapHours">The hours the current secret keeps signing; zero retires it.</param>
    /// <returns>The new secret, which cannot be shown again.</returns>
    public string Issue(WebhookEndpoint endpoint, int overlapHours)
    {
        ArgumentNullException.ThrowIfNull(endpoint);
        var keep = overlapHours > 0 && endpoint.ProtectedSecret.Length > 0;
        endpoint.ProtectedPreviousSecret = keep ? endpoint.ProtectedSecret : null;
        endpoint.PreviousSecretExpiresAt = keep ? time.GetUtcNow().UtcDateTime.AddHours(overlapHours) : null;

        var secret = WebhookPolicy.SecretPrefix + RandomNumberGenerator.GetString(Alphabet, Length);
        endpoint.ProtectedSecret = protector.Protect(secret);
        endpoint.SecretHint = secret[^HintLength..];
        return secret;
    }

    /// <summary>The secrets a payload is signed with: the current one, and the previous one while its overlap lasts.</summary>
    /// <param name="endpoint">The endpoint.</param>
    /// <returns>The secrets.</returns>
    public IReadOnlyList<string> SigningSecrets(WebhookEndpoint endpoint)
    {
        ArgumentNullException.ThrowIfNull(endpoint);
        List<string> secrets = [protector.Unprotect(endpoint.ProtectedSecret)];
        if (endpoint.ProtectedPreviousSecret is { } previous && endpoint.PreviousSecretExpiresAt > time.GetUtcNow().UtcDateTime)
        {
            secrets.Add(protector.Unprotect(previous));
        }

        return secrets;
    }
}
