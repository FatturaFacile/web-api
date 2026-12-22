// <copyright file="CloneGelatoRecipeCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.ArtisanalGelato.Recipes;

/// <summary>
/// Validates <see cref="CloneGelatoRecipeCommand"/>.
/// </summary>
public sealed class CloneGelatoRecipeCommandValidator : AbstractValidator<CloneGelatoRecipeCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="CloneGelatoRecipeCommandValidator"/> class.
    /// </summary>
    public CloneGelatoRecipeCommandValidator()
    {
        _ = RuleFor(x => x.Code.Value)
            .MaximumLength(48)
            .When(x => x.Code.Value is not null);
    }
}
