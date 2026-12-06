// <copyright file="PrivacyJson.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;

namespace FatturaFacile.Application.Privacy.Compliance;

/// <summary>
/// Builds the free-form JSON values stored by the privacy tables.
/// </summary>
public static class PrivacyJson
{
    /// <summary>
    /// Serializes a value (maps and lists with snake case keys) to a detached JSON element.
    /// </summary>
    /// <param name="value">The value.</param>
    /// <returns>The JSON element.</returns>
    public static JsonElement ToElement(object? value) => JsonSerializer.SerializeToElement(value, JsonSerializerOptions.Default);
}
