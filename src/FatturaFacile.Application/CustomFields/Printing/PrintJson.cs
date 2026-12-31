// <copyright file="PrintJson.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;

namespace FatturaFacile.Application.CustomFields.Printing;

/// <summary>Defensive reading of the free form properties of blocks and styles.</summary>
public static class PrintJson
{
    /// <summary>Reads a property of an object.</summary>
    /// <param name="source">The object.</param>
    /// <param name="name">The property.</param>
    /// <returns>The value, or <see langword="null"/>.</returns>
    public static JsonElement? Get(JsonElement source, string name) =>
        source.ValueKind == JsonValueKind.Object && source.TryGetProperty(name, out var value) && value.ValueKind != JsonValueKind.Null ? value : null;

    /// <summary>Reads a text property.</summary>
    /// <param name="source">The object.</param>
    /// <param name="name">The property.</param>
    /// <returns>The text, or an empty one.</returns>
    public static string Text(JsonElement source, string name) =>
        Get(source, name) is { ValueKind: JsonValueKind.String } value ? value.GetString()! : string.Empty;

    /// <summary>Reads a number property (a number or a numeric text).</summary>
    /// <param name="source">The object.</param>
    /// <param name="name">The property.</param>
    /// <returns>The number, or <see langword="null"/>.</returns>
    public static double? Number(JsonElement source, string name) =>
        Get(source, name) is { } value && CustomFieldScalars.TryNumber(CustomFieldScalars.FromJson(value), out var number) ? number : null;

    /// <summary>Reads a number property limited to a range.</summary>
    /// <param name="source">The object.</param>
    /// <param name="name">The property.</param>
    /// <param name="fallback">The value when missing.</param>
    /// <param name="min">The smallest value.</param>
    /// <param name="max">The largest value.</param>
    /// <returns>The number.</returns>
    public static double Clamped(JsonElement source, string name, double fallback, double min, double max) =>
        Math.Clamp(Number(source, name) ?? fallback, min, max);

    /// <summary>Reads a boolean property.</summary>
    /// <param name="source">The object.</param>
    /// <param name="name">The property.</param>
    /// <param name="fallback">The value when missing.</param>
    /// <returns>The flag.</returns>
    public static bool Flag(JsonElement source, string name, bool fallback) =>
        Get(source, name) is { ValueKind: JsonValueKind.True or JsonValueKind.False } value ? value.GetBoolean() : fallback;

    /// <summary>Reads a list of texts.</summary>
    /// <param name="source">The object.</param>
    /// <param name="name">The property.</param>
    /// <param name="fallback">The list when missing.</param>
    /// <returns>The texts.</returns>
    public static IReadOnlyList<string> Texts(JsonElement source, string name, IReadOnlyList<string> fallback)
    {
        if (Get(source, name) is not { ValueKind: JsonValueKind.Array } list)
        {
            return fallback;
        }

        var texts = new List<string>();
        for (var index = 0; index < list.GetArrayLength() && index < 100; index++)
        {
            if (list[index].ValueKind == JsonValueKind.String)
            {
                texts.Add(list[index].GetString()!);
            }
        }

        return texts;
    }
}
