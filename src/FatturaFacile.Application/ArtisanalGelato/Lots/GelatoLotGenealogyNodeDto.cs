// <copyright file="GelatoLotGenealogyNodeDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json.Serialization;

namespace FatturaFacile.Application.ArtisanalGelato.Lots;

/// <summary>
/// A lot node in the genealogy tree.
/// </summary>
public sealed record GelatoLotGenealogyNodeDto
{
    /// <summary>Gets or initializes the lot identifier.</summary>
    [JsonPropertyName("id")]
    public Guid Id { get; init; }

    /// <summary>Gets or initializes the lot code.</summary>
    [JsonPropertyName("lot_code")]
    public string LotCode { get; init; } = string.Empty;

    /// <summary>Gets or initializes the lot kind.</summary>
    [JsonPropertyName("kind")]
    public string Kind { get; init; } = string.Empty;

    /// <summary>Gets or initializes the lot status.</summary>
    [JsonPropertyName("status")]
    public string Status { get; init; } = string.Empty;

    /// <summary>Gets or initializes the optional recipe identifier.</summary>
    [JsonPropertyName("recipe_id")]
    public Guid? RecipeId { get; init; }

    /// <summary>Gets or initializes the finished yield in grams.</summary>
    [JsonPropertyName("yield_grams")]
    public decimal? YieldGrams { get; init; }

    /// <summary>Gets or initializes the raw material and base lot consumptions of this lot.</summary>
    [JsonPropertyName("consumptions")]
    public IReadOnlyList<GelatoLotConsumptionDto> Consumptions { get; init; } = [];

    /// <summary>Gets or initializes the child flavor lots (populated on descendant nodes).</summary>
    [JsonPropertyName("descendants")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public IReadOnlyList<GelatoLotGenealogyNodeDto>? Descendants { get; init; }
}
