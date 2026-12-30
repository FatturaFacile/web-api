// <copyright file="DossierJson.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Security.Cryptography;
using System.Text;
using System.Text.Json;

namespace FatturaFacile.Application.TransferPricing;

/// <summary>The stored form of a dossier.</summary>
public static class DossierJson
{
    private static readonly JsonSerializerOptions Options = new() { PropertyNamingPolicy = JsonNamingPolicy.SnakeCaseLower };

    /// <summary>Writes a part.</summary>
    /// <typeparam name="T">The part.</typeparam>
    /// <param name="value">The value.</param>
    /// <returns>The JSON.</returns>
    public static string Write<T>(T value) => JsonSerializer.Serialize(value, Options);

    /// <summary>Reads a part.</summary>
    /// <typeparam name="T">The part.</typeparam>
    /// <param name="json">The JSON.</param>
    /// <returns>The value.</returns>
    public static T Read<T>(string json) => JsonSerializer.Deserialize<T>(json, Options)!;

    /// <summary>Gets the SHA-256 of the two dossiers.</summary>
    /// <param name="italian">The Italian file as JSON.</param>
    /// <param name="swiss">The Swiss file as JSON.</param>
    /// <returns>The lower case hexadecimal hash.</returns>
    public static string Checksum(string italian, string swiss) =>
        Convert.ToHexStringLower(SHA256.HashData(Encoding.UTF8.GetBytes("[" + italian + "," + swiss + "]")));
}
