// <copyright file="TimeAuditChain.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Security.Cryptography;
using System.Text;
using System.Text.Encodings.Web;
using System.Text.Json;

namespace FatturaFacile.Application.HumanResources.WorkingTime;

/// <summary>
/// The SHA-256 hash chain of the working time history (CJEU C-55/18): every entry is hashed together with the hash of
/// the previous entry of the company, so a changed or removed entry breaks the chain.
/// </summary>
public static class TimeAuditChain
{
    private static readonly JsonSerializerOptions Options = new() { Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping };

    /// <summary>Writes values as JSON with the keys in ordinal order.</summary>
    /// <param name="values">The values (text, whole numbers, booleans and nulls), or null.</param>
    /// <returns>The JSON, or null.</returns>
    public static string? Canonical(IReadOnlyDictionary<string, object?>? values) =>
        values is null ? null : JsonSerializer.Serialize(Sorted(values), Options);

    /// <summary>Computes the hash of an entry.</summary>
    /// <param name="entry">The content of the entry.</param>
    /// <param name="prevHash">The hash of the previous entry, or null for the first one.</param>
    /// <returns>The hash as 64 lowercase hexadecimal digits.</returns>
    public static string ComputeHash(TimeAuditContent entry, string? prevHash)
    {
        ArgumentNullException.ThrowIfNull(entry);
        var canonical = new SortedDictionary<string, object?>(StringComparer.Ordinal)
        {
            ["tenant_id"] = entry.TenantId.ToString("D"),
            ["user_id"] = entry.UserId?.ToString("D") ?? string.Empty,
            ["entity_type"] = entry.EntityType,
            ["entity_id"] = entry.EntityId?.ToString("D") ?? string.Empty,
            ["action"] = entry.Action,
            ["before_values"] = entry.Before is null ? null : Sorted(entry.Before),
            ["after_values"] = entry.After is null ? null : Sorted(entry.After),
            ["actor_id"] = entry.ActorId?.ToString("D") ?? string.Empty,
            ["occurred_at"] = entry.OccurredAt.ToString("yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture),
            ["prev_hash"] = prevHash,
        };
        return Convert.ToHexStringLower(SHA256.HashData(Encoding.UTF8.GetBytes(JsonSerializer.Serialize(canonical, Options))));
    }

    private static SortedDictionary<string, object?> Sorted(IReadOnlyDictionary<string, object?> values) =>
        new(values.ToDictionary(x => x.Key, x => x.Value, StringComparer.Ordinal), StringComparer.Ordinal);
}
