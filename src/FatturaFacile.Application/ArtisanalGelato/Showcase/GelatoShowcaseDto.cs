// <copyright file="GelatoShowcaseDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json.Serialization;

namespace FatturaFacile.Application.ArtisanalGelato.Showcase;

/// <summary>
/// Current active showcase wells for a location.
/// </summary>
public sealed record GelatoShowcaseDto
{
    /// <summary>Gets or initializes the showcase location key.</summary>
    [JsonPropertyName("location_key")]
    public string LocationKey { get; init; } = string.Empty;

    /// <summary>Gets or initializes the active slots ordered by slot number.</summary>
    [JsonPropertyName("slots")]
    public IReadOnlyList<GelatoShowcaseSlotDto> Slots { get; init; } = [];
}
