// <copyright file="ReturnPhotoUrls.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;

namespace FatturaFacile.Domain.Returns;

/// <summary>
/// Stores the photo addresses of a return or of a return line as a JSON array.
/// </summary>
public static class ReturnPhotoUrls
{
    /// <summary>The maximum length of one address.</summary>
    public const int MaxLength = 500;

    /// <summary>
    /// Writes the addresses.
    /// </summary>
    /// <param name="urls">The addresses.</param>
    /// <returns>The JSON array.</returns>
    public static string Write(IReadOnlyList<string>? urls) => JsonSerializer.Serialize(urls ?? []);

    /// <summary>
    /// Reads the addresses.
    /// </summary>
    /// <param name="json">The JSON array, if any.</param>
    /// <returns>The addresses (none when nothing was stored).</returns>
    public static IReadOnlyList<string> Read(string? json) =>
        string.IsNullOrWhiteSpace(json) ? [] : JsonSerializer.Deserialize<List<string>>(json) ?? [];
}
