// <copyright file="ListGelatoRecipesQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ArtisanalGelato.Recipes;

/// <summary>
/// Lists balanced gelato recipes ordered by code, optionally filtered by kind.
/// </summary>
/// <param name="Kind">Optional recipe kind filter.</param>
public sealed record ListGelatoRecipesQuery(string? Kind) : IQuery<IReadOnlyList<GelatoRecipeDto>>;
