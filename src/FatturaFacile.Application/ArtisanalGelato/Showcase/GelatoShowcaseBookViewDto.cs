// <copyright file="GelatoShowcaseBookViewDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using System.Text.Json.Serialization;

namespace FatturaFacile.Application.ArtisanalGelato.Showcase;

/// <summary>
/// Published showcase allergen book view (for authenticated countertop/TV view and signed public QR view).
/// </summary>
public sealed record GelatoShowcaseBookViewDto
{
    /// <summary>Gets or initializes the showcase location key.</summary>
    [JsonPropertyName("location_key")]
    public string LocationKey { get; init; } = string.Empty;

    /// <summary>Gets or initializes the regulatory jurisdiction ("IT" or "CH").</summary>
    [JsonPropertyName("jurisdiction")]
    public string Jurisdiction { get; init; } = string.Empty;

    /// <summary>Gets or initializes the book version number.</summary>
    [JsonPropertyName("version")]
    public int Version { get; init; }

    /// <summary>Gets or initializes the publication UTC timestamp.</summary>
    [JsonPropertyName("published_at")]
    public DateTimeOffset PublishedAt { get; init; }

    /// <summary>Gets or initializes the localized allergen books keyed by locale.</summary>
    [JsonPropertyName("books")]
    public IReadOnlyDictionary<string, JsonElement> Books { get; init; } =
        new Dictionary<string, JsonElement>(StringComparer.Ordinal);

    /// <summary>Gets or initializes the signed public QR URLs keyed by locale (omitted on public endpoint).</summary>
    [JsonPropertyName("public_urls")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public IReadOnlyDictionary<string, string>? PublicUrls { get; init; }
}
