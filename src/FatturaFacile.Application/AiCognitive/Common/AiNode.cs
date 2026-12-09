// <copyright file="AiNode.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using System.Text.Json.Nodes;

namespace FatturaFacile.Application.AiCognitive.Common;

/// <summary>
/// Tolerant readers of the values a model returns: a number may come as a string and a score is clamped to the range 0 to 1.
/// </summary>
public static class AiNode
{
    /// <summary>Reads a scalar as text.</summary>
    /// <param name="node">The node.</param>
    /// <returns>The text; <see langword="null"/> for a missing value, an object or an array.</returns>
    public static string? Text(JsonNode? node)
    {
        return node switch
        {
            JsonValue value when value.TryGetValue<string>(out var text) => text,
            JsonValue value => ScalarText(value),
            _ => null,
        };
    }

    /// <summary>Reads a JSON string and nothing else.</summary>
    /// <param name="node">The node.</param>
    /// <returns>The text; <see langword="null"/> for a missing value or a value that is not a JSON string.</returns>
    public static string? StringOnly(JsonNode? node) =>
        node is JsonValue value && value.TryGetValue<string>(out var text) ? text : null;

    /// <summary>Reads a number, accepting a number written as text.</summary>
    /// <param name="node">The node.</param>
    /// <returns>The number, or <see langword="null"/> when the node is no number.</returns>
    public static decimal? Number(JsonNode? node)
    {
        return node switch
        {
            JsonValue value when value.TryGetValue<decimal>(out var number) => number,
            JsonValue value => TextNumber(value),
            _ => null,
        };
    }

    /// <summary>Reads a confidence score.</summary>
    /// <param name="node">The node.</param>
    /// <returns>The score clamped to 0..1 and rounded to two decimals; zero when the node is no number.</returns>
    public static decimal Score(JsonNode? node) =>
        Number(node) is { } number ? Math.Round(Math.Max(0m, Math.Min(1m, number)), 2, MidpointRounding.AwayFromZero) : 0m;

    private static string? ScalarText(JsonValue value) =>
        value.GetValueKind() is JsonValueKind.Number or JsonValueKind.True or JsonValueKind.False ? value.ToJsonString() : null;

    private static decimal? TextNumber(JsonValue value) =>
        value.TryGetValue<string>(out var text) && AiText.TryNumber(text, out var parsed) ? parsed : null;
}
