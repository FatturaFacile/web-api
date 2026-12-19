// <copyright file="SignatureJson.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;

namespace FatturaFacile.Application.ElectronicSignature;

/// <summary>Reads and writes the JSON columns of the signature entities.</summary>
public static class SignatureJson
{
    private static readonly JsonSerializerOptions Options = new(JsonSerializerDefaults.Web) { PropertyNamingPolicy = JsonNamingPolicy.SnakeCaseLower };

    /// <summary>Writes the metadata of an envelope.</summary>
    /// <param name="metadata">The metadata.</param>
    /// <returns>The JSON.</returns>
    public static string Write(SignatureEnvelopeMetadata metadata) => JsonSerializer.Serialize(metadata, Options);

    /// <summary>Writes a signature box.</summary>
    /// <param name="box">The box.</param>
    /// <returns>The JSON.</returns>
    public static string Write(SignatureBox box) => JsonSerializer.Serialize(box, Options);

    /// <summary>Writes a list of numbers.</summary>
    /// <param name="values">The numbers.</param>
    /// <returns>The JSON.</returns>
    public static string Write(IReadOnlyList<int> values) => JsonSerializer.Serialize(values, Options);

    /// <summary>Writes the identity data of a recipient.</summary>
    /// <param name="values">The values by name.</param>
    /// <returns>The JSON.</returns>
    public static string Write(IReadOnlyDictionary<string, string> values) => JsonSerializer.Serialize(values, Options);

    /// <summary>Writes the settings of a provider configuration.</summary>
    /// <param name="settings">The settings.</param>
    /// <returns>The JSON.</returns>
    public static string Write(SignatureProviderSettingsDto settings) => JsonSerializer.Serialize(settings, Options);

    /// <summary>Reads the settings of a provider configuration.</summary>
    /// <param name="json">The JSON, or <see langword="null"/>.</param>
    /// <returns>The settings, or <see langword="null"/> when there are none.</returns>
    public static SignatureProviderSettingsDto? ReadSettings(string? json) => Read<SignatureProviderSettingsDto>(json);

    /// <summary>Reads the metadata of an envelope.</summary>
    /// <param name="json">The JSON, or <see langword="null"/>.</param>
    /// <returns>The metadata, empty when there is none or it cannot be read.</returns>
    public static SignatureEnvelopeMetadata ReadMetadata(string? json) => Read<SignatureEnvelopeMetadata>(json) ?? new SignatureEnvelopeMetadata();

    /// <summary>Reads a signature box.</summary>
    /// <param name="json">The JSON, or <see langword="null"/>.</param>
    /// <returns>The box, or <see langword="null"/> when there is none.</returns>
    public static SignatureBox? ReadBox(string? json) => Read<SignatureBox>(json);

    /// <summary>Reads a list of numbers.</summary>
    /// <param name="json">The JSON, or <see langword="null"/>.</param>
    /// <returns>The numbers, empty when there are none.</returns>
    public static IReadOnlyList<int> ReadNumbers(string? json) => Read<List<int>>(json) ?? [];

    /// <summary>Reads the identity data of a recipient.</summary>
    /// <param name="json">The JSON, or <see langword="null"/>.</param>
    /// <returns>The values by name, empty when there are none.</returns>
    public static IReadOnlyDictionary<string, string> ReadValues(string? json) => Read<Dictionary<string, string>>(json) ?? (IReadOnlyDictionary<string, string>)System.Collections.Frozen.FrozenDictionary<string, string>.Empty;

    private static T? Read<T>(string? json)
    {
        if (string.IsNullOrWhiteSpace(json))
        {
            return default;
        }

        try
        {
            return JsonSerializer.Deserialize<T>(json, Options);
        }
        catch (JsonException)
        {
            return default;
        }
    }
}
