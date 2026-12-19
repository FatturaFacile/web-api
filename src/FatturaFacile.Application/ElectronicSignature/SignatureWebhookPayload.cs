// <copyright file="SignatureWebhookPayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Domain.ElectronicSignature;

namespace FatturaFacile.Application.ElectronicSignature;

/// <summary>
/// What the callback of a provider says: which envelope (the identifier the provider gave it) and what happened. Providers name the
/// fields differently, so the usual names are accepted.
/// </summary>
/// <param name="ExternalId">The identifier of the envelope at the provider.</param>
/// <param name="Event">The event the provider reports, lowercase.</param>
public sealed record SignatureWebhookPayload(string ExternalId, string? Event)
{
    private static readonly string[] IdFields = ["envelope_id", "envelopeId", "external_id", "id"];
    private static readonly string[] EventFields = ["status", "event", "event_type", "type"];

    /// <summary>Reads a callback body.</summary>
    /// <param name="body">The JSON body.</param>
    /// <returns>The payload, or <see langword="null"/> when the body is not a JSON object that names the envelope.</returns>
    public static SignatureWebhookPayload? Parse(ReadOnlyMemory<byte> body)
    {
        try
        {
            using var document = JsonDocument.Parse(body);
            var root = document.RootElement;
            var id = root.ValueKind == JsonValueKind.Object ? Read(root, IdFields) : null;
            return id is null ? null : new SignatureWebhookPayload(id, Read(root, EventFields)?.ToLowerInvariant());
        }
        catch (JsonException)
        {
            return null;
        }
    }

    /// <summary>Tells the status an event moves an envelope to.</summary>
    /// <returns>The status, or <see langword="null"/> for an event that changes nothing (viewed, sent and so on).</returns>
    public string? TargetStatus() => Event switch
    {
        "completed" or "signed" or "finished" or "complete" => SignatureEnvelopeStatuses.Completed,
        "declined" or "rejected" or "refused" => SignatureEnvelopeStatuses.Declined,
        "expired" or "timeout" => SignatureEnvelopeStatuses.Expired,
        "cancelled" or "canceled" or "voided" or "revoked" => SignatureEnvelopeStatuses.Cancelled,
        _ => null,
    };

    private static string? Read(JsonElement root, string[] names)
    {
        foreach (var name in names)
        {
            if (!root.TryGetProperty(name, out var value))
            {
                continue;
            }

            var text = TextOf(value);
            if (!string.IsNullOrEmpty(text))
            {
                return text;
            }
        }

        return null;
    }

    private static string? TextOf(JsonElement value)
    {
        var number = value.ValueKind == JsonValueKind.Number ? value.GetRawText() : null;
        return number ?? (value.ValueKind == JsonValueKind.String ? value.GetString()?.Trim() : null);
    }
}
