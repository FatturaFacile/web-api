// <copyright file="GelatoRecipeSaveInput.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ArtisanalGelato.Recipes;

/// <summary>
/// Input parameters for persisting a balanced gelato recipe.
/// </summary>
/// <param name="Id">The recipe identifier when updating, or <see langword="null"/> when creating.</param>
/// <param name="Code">The unique recipe code.</param>
/// <param name="Name">The localized name map.</param>
/// <param name="Category">The recipe category.</param>
/// <param name="Kind">The recipe kind.</param>
/// <param name="BatchWeightGrams">Optional batch weight in grams.</param>
/// <param name="ServingPortionGrams">Optional serving portion weight in grams.</param>
/// <param name="TubWeightGrams">Optional tub weight in grams.</param>
/// <param name="OverrunPercent">Optional overrun percentage.</param>
/// <param name="IsDefrosted">Whether the recipe uses defrosted ingredients.</param>
/// <param name="Lines">The recipe lines.</param>
public sealed record GelatoRecipeSaveInput(
    Guid? Id,
    string Code,
    IReadOnlyDictionary<string, string> Name,
    string Category,
    string Kind,
    decimal? BatchWeightGrams,
    decimal? ServingPortionGrams,
    decimal? TubWeightGrams,
    decimal? OverrunPercent,
    bool? IsDefrosted,
    IReadOnlyList<GelatoRecipeLineInput> Lines);
