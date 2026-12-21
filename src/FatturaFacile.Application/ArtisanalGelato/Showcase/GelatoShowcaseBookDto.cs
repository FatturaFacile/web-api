// <copyright file="GelatoShowcaseBookDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using System.Text.Json.Serialization;

namespace FatturaFacile.Application.ArtisanalGelato.Showcase;

/// <summary>
/// Published showcase ingredient and allergen book DTO matching Laravel's "GelatoShowcaseBookResource".
/// </summary>
public sealed record GelatoShowcaseBookDto
{
    /// <summary>Gets or initializes the identifier.</summary>
    [JsonPropertyName("id")]
    public Guid Id { get; init; }

    /// <summary>Gets or initializes the showcase location key.</summary>
    [JsonPropertyName("location_key")]
    public string LocationKey { get; init; } = string.Empty;

    /// <summary>Gets or initializes the regulatory jurisdiction ("IT" or "CH").</summary>
    [JsonPropertyName("jurisdiction")]
    public string Jurisdiction { get; init; } = string.Empty;

    /// <summary>Gets or initializes the book version number.</summary>
    [JsonPropertyName("version")]
    public int Version { get; init; }

    /// <summary>Gets or initializes the localized book payload keyed by "it", "de", "fr", "en".</summary>
    [JsonPropertyName("payload")]
    public JsonElement? Payload { get; init; }

    /// <summary>Gets or initializes the publication UTC timestamp.</summary>
    [JsonPropertyName("published_at")]
    public DateTimeOffset PublishedAt { get; init; }
}
