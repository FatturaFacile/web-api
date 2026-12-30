// <copyright file="SiemJson.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;

namespace FatturaFacile.Application.Siem;

/// <summary>Reads stored JSON documents.</summary>
public static class SiemJson
{
    /// <summary>Parses a stored document.</summary>
    /// <param name="json">The JSON, possibly empty.</param>
    /// <returns>The element; an empty object without JSON.</returns>
    public static JsonElement Parse(string? json) => JsonSerializer.Deserialize<JsonElement>(string.IsNullOrEmpty(json) ? "{}" : json);
}
