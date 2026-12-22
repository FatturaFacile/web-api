// <copyright file="GelatoShowcaseSlotDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json.Serialization;

namespace FatturaFacile.Application.ArtisanalGelato.Showcase;

/// <summary>
/// An active showcase well slot with its assigned recipe.
/// </summary>
public sealed record GelatoShowcaseSlotDto
{
    /// <summary>Gets or initializes the 1-based showcase slot number.</summary>
    [JsonPropertyName("slot_number")]
    public int SlotNumber { get; init; }

    /// <summary>Gets or initializes the assigned recipe identifier.</summary>
    [JsonPropertyName("recipe_id")]
    public Guid RecipeId { get; init; }
}
