// <copyright file="OaiText.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json.Nodes;

namespace FatturaFacile.Application.OpenApiInvoice;

/// <summary>Small helpers for stored text and JSON.</summary>
public static class OaiText
{
    /// <summary>Cuts a text to a column length.</summary>
    /// <param name="value">The text.</param>
    /// <param name="length">The length.</param>
    /// <returns>The text, not longer than the length.</returns>
    public static string? Cut(string? value, int length) => value is null || value.Length <= length ? value : value[..length];

    /// <summary>Makes a safe file name part: lower case letters and digits, other runs as one underscore.</summary>
    /// <param name="value">The text.</param>
    /// <returns>At most 80 characters; empty when there is no letter or digit.</returns>
    public static string FileSlug(string value)
    {
        ArgumentNullException.ThrowIfNull(value);
        var builder = new System.Text.StringBuilder();
        foreach (var character in value.ToLowerInvariant())
        {
            if (char.IsAsciiLetterOrDigit(character))
            {
                _ = builder.Append(character);
            }
            else if (builder.Length > 0 && builder[^1] != '_')
            {
                _ = builder.Append('_');
            }
        }

        return Cut(builder.ToString().TrimEnd('_'), 80)!;
    }

    /// <summary>Gets a property as text, when it is a scalar.</summary>
    /// <param name="source">The object.</param>
    /// <param name="name">The property.</param>
    /// <returns>The text, or <see langword="null"/>.</returns>
    public static string? Read(JsonObject? source, string name) => source?[name] is JsonValue value ? value.ToString() : null;

    /// <summary>Gets a property as a boolean.</summary>
    /// <param name="source">The object.</param>
    /// <param name="name">The property.</param>
    /// <returns>The value, or <see langword="null"/> when it is not a boolean.</returns>
    public static bool? ReadBool(JsonObject? source, string name) =>
        source?[name] is JsonValue value && value.TryGetValue<bool>(out var flag) ? flag : null;
}
