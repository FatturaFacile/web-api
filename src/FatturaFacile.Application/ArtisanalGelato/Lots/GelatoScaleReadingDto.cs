// <copyright file="GelatoScaleReadingDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json.Serialization;

namespace FatturaFacile.Application.ArtisanalGelato.Lots;

/// <summary>
/// Recorded scale reading DTO.
/// </summary>
public sealed record GelatoScaleReadingDto
{
    /// <summary>Gets or initializes the identifier.</summary>
    [JsonPropertyName("id")]
    public Guid Id { get; init; }

    /// <summary>Gets or initializes the optional production lot identifier.</summary>
    [JsonPropertyName("lot_id")]
    public Guid? LotId { get; init; }

    /// <summary>Gets or initializes the optional technical ingredient identifier.</summary>
    [JsonPropertyName("ingredient_id")]
    public Guid? IngredientId { get; init; }

    /// <summary>Gets or initializes the measured weight in grams.</summary>
    [JsonPropertyName("grams")]
    public decimal Grams { get; init; }

    /// <summary>Gets or initializes the reading source.</summary>
    [JsonPropertyName("source")]
    public string Source { get; init; } = string.Empty;

    /// <summary>Gets or initializes the optional scale device identifier.</summary>
    [JsonPropertyName("device")]
    public string? Device { get; init; }

    /// <summary>Gets or initializes the UTC timestamp of the reading.</summary>
    [JsonPropertyName("read_at")]
    public DateTimeOffset ReadAt { get; init; }
}
