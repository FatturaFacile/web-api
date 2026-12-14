// <copyright file="GradingJson.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;

namespace FatturaFacile.Application.Returns.Grading;

/// <summary>
/// Reads and writes the free JSON structures of the grading (the checklist of the bench and the steps of a work order), which are
/// stored as text like the JSON columns of Laravel.
/// </summary>
public static class GradingJson
{
    /// <summary>The steps of the work order of a unit converted to B-stock when the request names none.</summary>
    public const string DefaultSteps = /*lang=json,strict*/ "{\"cleaning\":true,\"testing\":true,\"repackaging\":true,\"relabeling\":true}";

    /// <summary>The JSON of an empty list.</summary>
    public const string EmptyList = "[]";

    /// <summary>
    /// Reads a stored structure; an absent one reads as an empty list.
    /// </summary>
    /// <param name="json">The stored text.</param>
    /// <returns>The structure.</returns>
    public static JsonElement Read(string? json) =>
        JsonSerializer.Deserialize<JsonElement>(string.IsNullOrWhiteSpace(json) ? EmptyList : json);

    /// <summary>
    /// Writes a structure of a request as text.
    /// </summary>
    /// <param name="value">The structure, or <see langword="null"/>.</param>
    /// <param name="fallback">The text to store when the request sent none.</param>
    /// <returns>The text.</returns>
    public static string Write(JsonElement? value, string fallback) => value is { } element ? element.GetRawText() : fallback;
}
