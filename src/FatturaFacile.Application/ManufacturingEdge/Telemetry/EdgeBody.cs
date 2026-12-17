// <copyright file="EdgeBody.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text.Json;
using System.Text.Json.Nodes;
using FatturaFacile.Application.Exceptions;
using FluentValidation.Results;

namespace FatturaFacile.Application.ManufacturingEdge.Telemetry;

/// <summary>Reads the signed bodies, which are bound as text so that the signature covers them exactly.</summary>
public static class EdgeBody
{
    /// <summary>The largest batch of a gateway.</summary>
    public const int MaximumItems = 500;

    /// <summary>Reads the named non empty array of objects.</summary>
    /// <param name="body">The raw body.</param>
    /// <param name="name">The property.</param>
    /// <param name="maximum">The largest number of items.</param>
    /// <param name="root">The parsed body.</param>
    /// <returns>The items.</returns>
    /// <exception cref="RequestValidationException">The array is missing, empty or too long.</exception>
    public static JsonArray Items(string body, string name, int maximum, out JsonObject root)
    {
        JsonNode? node;
        try
        {
            node = JsonNode.Parse(body);
        }
        catch (JsonException)
        {
            node = null;
        }

        root = node as JsonObject ?? [];
        return root[name] is JsonArray { Count: > 0 } items && items.Count <= maximum ? items : throw Invalid(name);
    }

    /// <summary>Builds the validation error of a field.</summary>
    /// <param name="field">The field.</param>
    /// <returns>The error.</returns>
    public static RequestValidationException Invalid(string field)
    {
        var failure = new ValidationFailure(field, "The " + field + " field is invalid.");
        return new RequestValidationException(new Dictionary<string, IReadOnlyList<string>>(StringComparer.Ordinal) { [field] = [failure.ErrorMessage] });
    }

    /// <summary>Reads a string value.</summary>
    /// <param name="node">The node.</param>
    /// <returns>The string, or null.</returns>
    public static string? Text(JsonNode? node) => node is JsonValue value && value.TryGetValue(out string? text) ? text : null;

    /// <summary>Reads a timestamp as UTC.</summary>
    /// <param name="node">The node.</param>
    /// <returns>The instant, or null.</returns>
    public static DateTime? Instant(JsonNode? node) =>
        DateTimeOffset.TryParse(Text(node), CultureInfo.InvariantCulture, DateTimeStyles.AssumeUniversal, out var instant) ? instant.UtcDateTime : null;
}
