// <copyright file="FieldMasker.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json.Nodes;
using FatturaFacile.Application.Iam.Roles;

namespace FatturaFacile.Api.Authorization;

/// <summary>Removes or masks the restricted fields of a serialized response; raw values never leave it.</summary>
public static class FieldMasker
{
    /// <summary>The text that replaces a masked value.</summary>
    public const string Mask = "•••";

    private const string Iban = "iban";

    private const int Shortest = 8;

    /// <summary>Applies the policies to an object or to every object of a list.</summary>
    /// <param name="data">The data of the response.</param>
    /// <param name="policies">The masked and hidden fields.</param>
    /// <returns>The names of the fields that were changed.</returns>
    public static IReadOnlyList<string> Apply(JsonNode? data, IReadOnlyList<RoleFieldPolicyDto> policies)
    {
        ArgumentNullException.ThrowIfNull(policies);
        var applied = new SortedSet<string>(StringComparer.Ordinal);
        var rows = data is JsonArray array ? array.ToList() : [data];
        foreach (var row in rows.OfType<JsonObject>())
        {
            foreach (var policy in policies.Where(p => row.ContainsKey(p.Field)))
            {
                if (string.Equals(policy.Visibility, "hidden", StringComparison.Ordinal))
                {
                    _ = row.Remove(policy.Field);
                }
                else
                {
                    row[policy.Field] = string.Equals(policy.Kind, Iban, StringComparison.Ordinal) ? MaskIban(row[policy.Field]?.ToString()) : Mask;
                }

                _ = applied.Add(policy.Field);
            }
        }

        return [.. applied];
    }

    /// <summary>Keeps the country letters and the last four characters of an IBAN.</summary>
    /// <param name="iban">The IBAN.</param>
    /// <returns>The masked text.</returns>
    public static string MaskIban(string? iban)
    {
        var compact = string.Concat((iban ?? string.Empty).Where(c => !char.IsWhiteSpace(c))).ToUpperInvariant();
        if (compact.Length < Shortest || !char.IsAsciiLetterUpper(compact[0]) || !char.IsAsciiLetterUpper(compact[1]))
        {
            return Mask;
        }

        var masked = compact[..2] + new string('*', compact.Length - 6) + compact[^4..];
        return string.Join(' ', masked.Chunk(4).Select(c => new string(c)));
    }
}
