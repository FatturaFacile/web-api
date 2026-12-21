// <copyright file="ListGelatoIngredientsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ArtisanalGelato.Ingredients;

/// <summary>
/// Lists active technical ingredients (global catalog + active tenant), optionally filtered by category and search text.
/// </summary>
/// <param name="Category">Optional category filter.</param>
/// <param name="Search">Optional case-insensitive substring match against code or localized name.</param>
public sealed record ListGelatoIngredientsQuery(string? Category, string? Search) : IQuery<IReadOnlyList<GelatoIngredientDto>>;
