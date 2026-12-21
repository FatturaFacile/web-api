// <copyright file="ScaleGelatoRecipeCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using MediatR;

namespace FatturaFacile.Application.ArtisanalGelato.Recipes;

/// <summary>
/// Scales a balanced gelato recipe to a target batch weight in grams.
/// </summary>
public sealed record ScaleGelatoRecipeCommand : IRequest<GelatoScaledRecipeDto>
{
    /// <summary>Gets or initializes the recipe identifier.</summary>
    public Guid RecipeId { get; init; }

    /// <summary>Gets or initializes the target batch weight in grams.</summary>
    public Optional<decimal?> BatchWeightGrams { get; init; }
}
