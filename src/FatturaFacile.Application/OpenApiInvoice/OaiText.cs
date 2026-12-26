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
