// <copyright file="ScaleGelatoRecipeCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.ArtisanalGelato.Recipes;

/// <summary>
/// Validates <see cref="ScaleGelatoRecipeCommand"/>.
/// </summary>
public sealed class ScaleGelatoRecipeCommandValidator : AbstractValidator<ScaleGelatoRecipeCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="ScaleGelatoRecipeCommandValidator"/> class.
    /// </summary>
    public ScaleGelatoRecipeCommandValidator()
    {
        _ = RuleFor(x => x.BatchWeightGrams.Value)
            .NotNull().WithMessage("The batch_weight_grams field is required.")
            .GreaterThan(0m)
            .LessThanOrEqualTo(1_000_000m);
    }
}
