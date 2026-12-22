// <copyright file="SaveGelatoRecipeCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using MediatR;

namespace FatturaFacile.Application.ArtisanalGelato.Recipes;

/// <summary>
/// Creates or replaces a balanced gelato recipe and recomputes its physico-chemical vector.
/// </summary>
public sealed record SaveGelatoRecipeCommand : IRequest<GelatoRecipeDto>
{
    /// <summary>Gets or initializes the recipe identifier when updating, or <see langword="null"/> when creating.</summary>
    public Guid? Id { get; init; }

    /// <summary>Gets or initializes the unique recipe code.</summary>
    public Optional<string?> Code { get; init; }

    /// <summary>Gets or initializes the localized name map ("it", "de", "fr", "en").</summary>
    public Optional<IReadOnlyDictionary<string, string?>?> Name { get; init; }

    /// <summary>Gets or initializes the recipe category.</summary>
    public Optional<string?> Category { get; init; }

    /// <summary>Gets or initializes the recipe kind.</summary>
    public Optional<string?> Kind { get; init; }

    /// <summary>Gets or initializes the optional standard batch weight in grams.</summary>
    public Optional<decimal?> BatchWeightGrams { get; init; }

    /// <summary>Gets or initializes the optional serving portion weight in grams.</summary>
    public Optional<decimal?> ServingPortionGrams { get; init; }

    /// <summary>Gets or initializes the optional tub weight in grams.</summary>
    public Optional<decimal?> TubWeightGrams { get; init; }

    /// <summary>Gets or initializes the optional overrun percentage.</summary>
    public Optional<decimal?> OverrunPercent { get; init; }

    /// <summary>Gets or initializes whether the recipe uses defrosted ingredients.</summary>
    public Optional<bool?> IsDefrosted { get; init; }

    /// <summary>Gets or initializes the recipe lines.</summary>
    public Optional<IReadOnlyList<GelatoRecipeLineInput>?> Lines { get; init; }
}
