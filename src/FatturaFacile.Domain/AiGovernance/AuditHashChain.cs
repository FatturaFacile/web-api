// <copyright file="AuditHashChain.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Security.Cryptography;
using System.Text;
using System.Text.Encodings.Web;
using System.Text.Json;

namespace FatturaFacile.Domain.AiGovernance;

/// <summary>
/// Tamper evidence of the AI transparency register (Laravel "AuditHashChain"): every record carries the SHA-256 of its immutable
/// content chained to the hash of the previous record of the tenant. The review fields (status, hitl_*) are not part of the hash,
/// because a human decision is added later by design.
/// </summary>
public static class AuditHashChain
{
    /// <summary>The previous hash of the first record of a tenant.</summary>
    public const string Genesis = "0000000000000000000000000000000000000000000000000000000000000000";

    /// <summary>The length of a hash (a SHA-256 in hexadecimal).</summary>
    public const int HashLength = 64;

    /// <summary>The format of the creation time inside the hash: second precision, so that the hash can be recomputed from the stored value.</summary>
    public const string TimeFormat = "yyyy-MM-dd HH:mm:ss";

    private static readonly JsonWriterOptions WriterOptions = new() { Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping };

    /// <summary>Gets the fields covered by the hash, in their fixed order.</summary>
    public static IReadOnlyList<string> HashedFields { get; } =
    [
        "tenant_id", "chain_sequence", "correlation_id", "user_id", "feature_code", "data_sensitivity_class", "provider_used", "model_used",
        "region_code", "is_sovereign_route", "pii_entities_detected_count", "pii_entity_types_summary", "prompt_sanitized_preview",
        "response_sanitized_preview", "requires_hitl", "latency_ms", "created_at",
    ];

    /// <summary>Computes the hash of a record.</summary>
    /// <param name="record">The hashed fields of the record; a missing field counts as null. A boolean counts as 0 or 1 and a dictionary is written sorted by key.</param>
    /// <param name="previousHash">The hash of the previous record of the tenant, or <see cref="Genesis"/>.</param>
    /// <returns>The SHA-256 in lowercase hexadecimal.</returns>
    public static string Hash(IReadOnlyDictionary<string, object?> record, string previousHash)
    {
        ArgumentNullException.ThrowIfNull(record);
        ArgumentNullException.ThrowIfNull(previousHash);
        using var stream = new MemoryStream();
        using (var writer = new Utf8JsonWriter(stream, WriterOptions))
        {
            writer.WriteStartObject();
            foreach (var field in HashedFields)
            {
                writer.WritePropertyName(field);
                WriteValue(writer, record.TryGetValue(field, out var value) ? value : null);
            }

            writer.WriteEndObject();
        }

        var payload = previousHash + "|" + Encoding.UTF8.GetString(stream.ToArray());
        return Convert.ToHexStringLower(SHA256.HashData(Encoding.UTF8.GetBytes(payload)));
    }

    private static void WriteValue(Utf8JsonWriter writer, object? value)
    {
        switch (value)
        {
            case null:
                writer.WriteNullValue();
                break;
            case bool flag:
                writer.WriteNumberValue(flag ? 1 : 0);
                break;
            case int number:
                writer.WriteNumberValue(number);
                break;
            case long number:
                writer.WriteNumberValue(number);
                break;
            case IReadOnlyDictionary<string, int> counts:
                WriteCounts(writer, counts);
                break;
            default:
                writer.WriteStringValue(Convert.ToString(value, CultureInfo.InvariantCulture));
                break;
        }
    }

    private static void WriteCounts(Utf8JsonWriter writer, IReadOnlyDictionary<string, int> counts)
    {
        if (counts.Count == 0)
        {
            // An empty PHP array is a JSON list.
            writer.WriteStartArray();
            writer.WriteEndArray();
            return;
        }

        writer.WriteStartObject();
        foreach (var pair in counts.OrderBy(p => p.Key, StringComparer.Ordinal))
        {
            writer.WriteNumber(pair.Key, pair.Value);
        }

        writer.WriteEndObject();
    }
}
