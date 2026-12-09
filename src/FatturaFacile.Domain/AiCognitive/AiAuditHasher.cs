// <copyright file="AiAuditHasher.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Security.Cryptography;
using System.Text;
using System.Text.Encodings.Web;
using System.Text.Json;

namespace FatturaFacile.Domain.AiCognitive;

/// <summary>
/// Computes and verifies the hash chain of the AI audit trail (Laravel "AiAuditor"). The hash is the SHA-256 of the JSON array
/// of the tenant, the sequence, the event, the actor, the subject, the provider, the model, the confidence (two decimals), the
/// payload, the previous hash and the time (ISO 8601, UTC), with the Laravel conventions: no escaping of slashes or non-ASCII
/// characters, and an empty object written as an empty array.
/// </summary>
public static class AiAuditHasher
{
    private static readonly JsonWriterOptions WriterOptions = new() { Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping };

    /// <summary>Computes the hash of an entry.</summary>
    /// <param name="entry">The entry.</param>
    /// <param name="tenantId">The tenant of the chain.</param>
    /// <param name="previousHash">The hash of the previous entry.</param>
    /// <returns>The hash in lower case hexadecimal.</returns>
    public static string Hash(AiAuditTrail entry, Guid? tenantId, string? previousHash)
    {
        ArgumentNullException.ThrowIfNull(entry);
        using var stream = new MemoryStream();
        using (var writer = new Utf8JsonWriter(stream, WriterOptions))
        {
            writer.WriteStartArray();
            WriteText(writer, tenantId?.ToString("D"));
            writer.WriteNumberValue(entry.Sequence);
            WriteText(writer, entry.EventType);
            WriteText(writer, entry.ActorUserId?.ToString("D"));
            WriteText(writer, entry.SubjectType);
            WriteText(writer, entry.SubjectId);
            WriteText(writer, entry.Provider);
            WriteText(writer, entry.Model);
            WriteText(writer, entry.Confidence?.ToString("0.00", CultureInfo.InvariantCulture));
            WritePayload(writer, entry.PayloadJson);
            WriteText(writer, previousHash);
            WriteText(writer, entry.CreatedAt.ToUniversalTime().ToString("yyyy-MM-dd'T'HH:mm:ss'+00:00'", CultureInfo.InvariantCulture));
            writer.WriteEndArray();
        }

        return Convert.ToHexStringLower(SHA256.HashData(stream.ToArray()));
    }

    /// <summary>Verifies the chain of a tenant.</summary>
    /// <param name="tenantId">The tenant.</param>
    /// <param name="entries">Every entry of the tenant, by sequence.</param>
    /// <returns>Whether the chain is intact and where it first breaks.</returns>
    public static AiAuditChainResult Verify(Guid? tenantId, IEnumerable<AiAuditTrail> entries)
    {
        ArgumentNullException.ThrowIfNull(entries);
        string? previous = null;
        var verified = 0;
        long expected = 1;
        foreach (var entry in entries)
        {
            var broken = entry.Sequence != expected
                || !string.Equals(entry.PreviousHash, previous, StringComparison.Ordinal)
                || !string.Equals(entry.Hash, Hash(entry, tenantId, previous), StringComparison.Ordinal);
            if (broken)
            {
                return new AiAuditChainResult(Valid: false, verified, entry.Sequence);
            }

            previous = entry.Hash;
            expected++;
            verified++;
        }

        return new AiAuditChainResult(Valid: true, verified, BrokenAt: null);
    }

    private static void WriteText(Utf8JsonWriter writer, string? value)
    {
        if (value is null)
        {
            writer.WriteNullValue();
            return;
        }

        writer.WriteStringValue(value);
    }

    private static void WritePayload(Utf8JsonWriter writer, string? payloadJson)
    {
        if (string.IsNullOrWhiteSpace(payloadJson))
        {
            writer.WriteStartArray();
            writer.WriteEndArray();
            return;
        }

        using var document = JsonDocument.Parse(Encoding.UTF8.GetBytes(payloadJson));
        WriteElement(writer, document.RootElement);
    }

#pragma warning disable IDISP004 // The enumerators of a JsonElement are structs that the framework disposes while it enumerates.
    private static void WriteElement(Utf8JsonWriter writer, JsonElement element)
    {
        if (element.ValueKind == JsonValueKind.Object)
        {
            // An empty object is an empty array in Laravel, which has no empty object.
            if (element.GetPropertyCount() == 0)
            {
                writer.WriteStartArray();
                writer.WriteEndArray();
                return;
            }

            writer.WriteStartObject();
            foreach (var property in element.EnumerateObject())
            {
                writer.WritePropertyName(property.Name);
                WriteElement(writer, property.Value);
            }

            writer.WriteEndObject();
        }
        else if (element.ValueKind == JsonValueKind.Array)
        {
            writer.WriteStartArray();
            foreach (var item in element.EnumerateArray())
            {
                WriteElement(writer, item);
            }

            writer.WriteEndArray();
        }
        else
        {
            element.WriteTo(writer);
        }
    }
#pragma warning restore IDISP004
}
