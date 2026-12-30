// <copyright file="WorkflowJson.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;

namespace FatturaFacile.Application.Workflows;

/// <summary>Reads the JSON documents stored with the workflow records.</summary>
public static class WorkflowJson
{
    /// <summary>The longest JSON document accepted for one field.</summary>
    public const int MaxLength = 20_000;

    /// <summary>Parses a stored document.</summary>
    /// <param name="json">The JSON text.</param>
    /// <returns>A detached element.</returns>
    public static JsonElement Element(string json)
    {
        using var document = JsonDocument.Parse(json);
        return document.RootElement.Clone();
    }

    /// <summary>Reads an integer member of a stored object.</summary>
    /// <param name="json">The JSON text.</param>
    /// <param name="name">The member.</param>
    /// <returns>The value, or null when missing or not an integer.</returns>
    public static int? Number(string json, string name)
    {
        var element = Element(json);
        return element.ValueKind == JsonValueKind.Object && element.TryGetProperty(name, out var value) ? WholeNumber(value) : null;
    }

    private static int? WholeNumber(JsonElement value) =>
        value.ValueKind == JsonValueKind.Number && value.TryGetInt32(out var number) ? number : null;
}
