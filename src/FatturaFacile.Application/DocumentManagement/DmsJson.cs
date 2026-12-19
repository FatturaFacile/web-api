// <copyright file="DmsJson.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;

namespace FatturaFacile.Application.DocumentManagement;

/// <summary>Reads and writes the JSON lists of roles stored by the document manager.</summary>
public static class DmsJson
{
    /// <summary>The list of no role: the item is open to every role.</summary>
    public const string EmptyList = "[]";

    /// <summary>Writes a list of roles.</summary>
    /// <param name="roles">The roles.</param>
    /// <returns>The JSON array.</returns>
    public static string WriteRoles(IEnumerable<string> roles)
    {
        ArgumentNullException.ThrowIfNull(roles);
        return JsonSerializer.Serialize(roles.Distinct(StringComparer.Ordinal).ToArray());
    }

    /// <summary>Reads a list of roles; a missing or broken value reads as no role.</summary>
    /// <param name="json">The JSON array.</param>
    /// <returns>The roles.</returns>
    public static IReadOnlyList<string> ReadRoles(string? json)
    {
        if (string.IsNullOrWhiteSpace(json))
        {
            return [];
        }

        try
        {
            return JsonSerializer.Deserialize<string[]>(json) ?? [];
        }
        catch (JsonException)
        {
            return [];
        }
    }

    /// <summary>Gets the text a stored list of roles contains when it names the role.</summary>
    /// <param name="role">The role.</param>
    /// <returns>The quoted role, as it appears in a stored list.</returns>
    public static string RoleToken(string role) => JsonSerializer.Serialize(role);
}
