// <copyright file="BalanceGelatoRecipeCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using MediatR;

namespace FatturaFacile.Application.ArtisanalGelato.Recipes;

/// <summary>
/// Runs either real-time balance preview (when <see cref="Targets"/> is omitted) or constrained auto-balancing.
/// </summary>
public sealed record BalanceGelatoRecipeCommand : IRequest<GelatoBalanceResultDto>
{
    /// <summary>Gets or initializes the recipe category.</summary>
    public Optional<string?> Category { get; init; }

    /// <summary>Gets or initializes the optional recipe identifier (for self-reference guard).</summary>
    public Optional<Guid?> RecipeId { get; init; }

    /// <summary>Gets or initializes the draft lines (required in preview mode).</summary>
    public Optional<IReadOnlyList<GelatoRecipeLineInput>?> Lines { get; init; }

    /// <summary>Gets or initializes the overrun percentage.</summary>
    public Optional<decimal?> OverrunPercent { get; init; }

    /// <summary>Gets or initializes the mix density in kg/L.</summary>
    public Optional<decimal?> MixDensity { get; init; }

    /// <summary>Gets or initializes the serving portion weight in grams.</summary>
    public Optional<decimal?> ServingPortionGrams { get; init; }

    /// <summary>Gets or initializes the tub weight in grams.</summary>
    public Optional<decimal?> TubWeightGrams { get; init; }

    /// <summary>Gets or initializes the auto-balance targets (required in auto_balance mode).</summary>
    public Optional<GelatoAutoBalanceTargetsInput?> Targets { get; init; }

    /// <summary>Gets or initializes the candidate ingredient pool (required when <see cref="Targets"/> is set).</summary>
    public Optional<IReadOnlyList<GelatoAutoBalancePoolItemInput>?> Pool { get; init; }
}
