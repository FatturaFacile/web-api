// <copyright file="SsoRoleMapping.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Collections.Immutable;
using System.Text.Json;

namespace FatturaFacile.Application.Iam.Sso;

/// <summary>
/// Reads, writes and applies the "external group or role value to tenant role" mapping stored as JSON on a provider.
/// </summary>
public static class SsoRoleMapping
{
    /// <summary>
    /// Serializes a mapping; an empty mapping is stored as <see langword="null"/>.
    /// </summary>
    /// <param name="mapping">The mapping.</param>
    /// <returns>The JSON text or <see langword="null"/>.</returns>
    public static string? Serialize(IReadOnlyDictionary<string, string?>? mapping)
    {
        if (mapping is null || mapping.Count == 0)
        {
            return null;
        }

        var clean = mapping
            .Where(p => !string.IsNullOrWhiteSpace(p.Key) && !string.IsNullOrWhiteSpace(p.Value))
            .ToDictionary(p => p.Key.Trim(), p => p.Value!.Trim(), StringComparer.Ordinal);
        return clean.Count == 0 ? null : JsonSerializer.Serialize(clean);
    }

    /// <summary>
    /// Parses a stored mapping; invalid or empty JSON gives an empty mapping.
    /// </summary>
    /// <param name="json">The stored JSON.</param>
    /// <returns>The mapping.</returns>
    public static IReadOnlyDictionary<string, string> Parse(string? json)
    {
        if (string.IsNullOrWhiteSpace(json))
        {
            return new Dictionary<string, string>(StringComparer.Ordinal);
        }

        try
        {
            var parsed = JsonSerializer.Deserialize<Dictionary<string, string>>(json);
            return parsed is null
                ? ImmutableDictionary<string, string>.Empty
                : parsed.ToDictionary(p => p.Key, p => p.Value, StringComparer.Ordinal);
        }
        catch (JsonException)
        {
            return new Dictionary<string, string>(StringComparer.Ordinal);
        }
    }

    /// <summary>
    /// Resolves the tenant role of an identity: the first external value with an assignable mapping wins.
    /// </summary>
    /// <param name="externalValues">The groups or role values asserted by the provider.</param>
    /// <param name="mapping">The configured mapping.</param>
    /// <returns>The tenant role or <see langword="null"/> when nothing matches.</returns>
    public static string? Resolve(IEnumerable<string> externalValues, IReadOnlyDictionary<string, string> mapping)
    {
        ArgumentNullException.ThrowIfNull(externalValues);
        ArgumentNullException.ThrowIfNull(mapping);
        foreach (var value in externalValues)
        {
            if (mapping.TryGetValue(value, out var role) && SsoRoles.IsAssignable(role))
            {
                return role;
            }
        }

        return null;
    }
}
