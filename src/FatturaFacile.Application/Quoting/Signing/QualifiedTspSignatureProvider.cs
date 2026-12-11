// <copyright file="QualifiedTspSignatureProvider.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using FatturaFacile.Application.Quoting.Common;
using FatturaFacile.Domain.Quoting;
using FatturaFacile.Domain.Repositories;
using Microsoft.Extensions.Options;

namespace FatturaFacile.Application.Quoting.Signing;

/// <summary>
/// The advanced and qualified electronic signatures, collected by a trust service provider (Laravel "QualifiedTspSignatureAdapter"):
/// the customer is sent to the ceremony of the provider and the provider calls back with a body authenticated by HMAC-SHA256.
/// </summary>
/// <param name="envelopes">The signature envelopes.</param>
/// <param name="options">The quoting settings.</param>
public sealed class QualifiedTspSignatureProvider(IRepository<CpqSignatureEnvelope> envelopes, IOptions<QuotingOptions> options) : IQuoteSignatureProvider
{
    private const string ReferencePrefix = "tsp_";

    private const int ReferenceBytes = 16;

    /// <inheritdoc/>
    public string Provider => options.Value.Tsp.Provider;

    /// <inheritdoc/>
    public Task<QuoteSignatureStepDto> InitiateAsync(CpqQuote quote, CpqSignatureEnvelope envelope, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(quote);
        ArgumentNullException.ThrowIfNull(envelope);
        var reference = ReferencePrefix + Convert.ToHexStringLower(RandomNumberGenerator.GetBytes(ReferenceBytes));
        envelope.SetProviderReference(reference);
        envelopes.Update(envelope);
        return Task.FromResult(new QuoteSignatureStepDto(envelope.Id, OtpSent: null, Channel: null, ExpiresAt: null, CeremonyUrl(quote, reference), reference));
    }

    /// <inheritdoc/>
    public Task<IReadOnlyDictionary<string, object?>> VerifyAsync(CpqSignatureEnvelope envelope, QuoteSignatureProof proof, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(envelope);
        ArgumentNullException.ThrowIfNull(proof);
        var secret = options.Value.Tsp.WebhookSecret;
        var payload = proof.Payload ?? string.Empty;
        var signature = (proof.Signature ?? string.Empty).ToLowerInvariant();
        if (secret.Length == 0 || payload.Length == 0 || !IsAuthentic(secret, payload, signature))
        {
            throw QuotingErrors.CallbackRejected();
        }

        var data = Completed(payload, envelope.ProviderReference) ?? throw QuotingErrors.CallbackRejected();
        return Task.FromResult<IReadOnlyDictionary<string, object?>>(new Dictionary<string, object?>(StringComparer.Ordinal)
        {
            ["method"] = "tsp",
            ["provider"] = Provider,
            ["provider_reference"] = envelope.ProviderReference,
            ["signature_level"] = Text(data, "level") ?? envelope.Level,
            ["certificate_serial"] = Text(data, "certificate_serial"),
            ["signed_at"] = Text(data, "signed_at"),
        });
    }

    private static string? Text(JsonElement data, string name) =>
        data.TryGetProperty(name, out var value) && value.ValueKind == JsonValueKind.String ? value.GetString() : null;

    private static JsonElement? Completed(string payload, string? reference)
    {
        try
        {
            var data = JsonSerializer.Deserialize<JsonElement>(payload);
            var completes = data.ValueKind == JsonValueKind.Object
                && string.Equals(Text(data, "reference"), reference, StringComparison.Ordinal)
                && string.Equals(Text(data, "status"), "completed", StringComparison.Ordinal);
            return completes ? data : null;
        }
        catch (JsonException)
        {
            return null;
        }
    }

    private static bool IsAuthentic(string secret, string payload, string signature)
    {
        var expected = Convert.ToHexStringLower(HMACSHA256.HashData(Encoding.UTF8.GetBytes(secret), Encoding.UTF8.GetBytes(payload)));
        return CryptographicOperations.FixedTimeEquals(Encoding.ASCII.GetBytes(expected), Encoding.ASCII.GetBytes(signature));
    }

    private Uri? CeremonyUrl(CpqQuote quote, string reference)
    {
        var baseUrl = options.Value.Tsp.CeremonyUrl;
        if (baseUrl.Length == 0)
        {
            return null;
        }

        var separator = baseUrl.Contains('?', StringComparison.Ordinal) ? '&' : '?';
        return new Uri($"{baseUrl}{separator}reference={Uri.EscapeDataString(reference)}&document={Uri.EscapeDataString(quote.QuoteNumber)}", UriKind.RelativeOrAbsolute);
    }
}
