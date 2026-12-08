// <copyright file="ItalianVatJson.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;

namespace FatturaFacile.Application.ItalianVat;

/// <summary>
/// Writes and reads the JSON columns of the Italian VAT records.
/// </summary>
public static class ItalianVatJson
{
    /// <summary>Serializes a value for storage.</summary>
    /// <typeparam name="T">The type.</typeparam>
    /// <param name="value">The value.</param>
    /// <returns>The JSON text.</returns>
    public static string Write<T>(T value) => JsonSerializer.Serialize(value, JsonSerializerOptions.Default);

    /// <summary>Reads a stored value.</summary>
    /// <typeparam name="T">The type.</typeparam>
    /// <param name="json">The JSON text.</param>
    /// <returns>The value.</returns>
    /// <exception cref="JsonException">The column holds no value.</exception>
    public static T Read<T>(string json)
        where T : class =>
        JsonSerializer.Deserialize<T>(json, JsonSerializerOptions.Default) ?? throw new JsonException("The stored value is empty.");
}
