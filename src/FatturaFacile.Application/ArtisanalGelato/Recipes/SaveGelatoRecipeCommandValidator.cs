// <copyright file="SaveGelatoRecipeCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.ArtisanalGelato;
using FluentValidation;

namespace FatturaFacile.Application.ArtisanalGelato.Recipes;

/// <summary>
/// Validates <see cref="SaveGelatoRecipeCommand"/>.
/// </summary>
public sealed class SaveGelatoRecipeCommandValidator : AbstractValidator<SaveGelatoRecipeCommand>
{
    private static readonly string[] RequiredLocales = ["it", "de", "fr", "en"];

    /// <summary>
    /// Initializes a new instance of the <see cref="SaveGelatoRecipeCommandValidator"/> class.
    /// </summary>
    public SaveGelatoRecipeCommandValidator()
    {
        _ = RuleFor(x => x.Code.Value)
            .NotEmpty().WithMessage("The code field is required.")
            .MaximumLength(48);

        _ = RuleFor(x => x.Name.Value)
            .NotNull().WithMessage("The name field is required.");

        _ = When(x => x.Name.Value is not null, () =>
        {
            foreach (var locale in RequiredLocales)
            {
                _ = RuleFor(x => x.Name.Value!)
                    .Must(map => map.TryGetValue(locale, out var val) && !string.IsNullOrWhiteSpace(val))
                    .WithName($"name.{locale}")
                    .WithMessage($"The name.{locale} field is required.");

                _ = RuleFor(x => x.Name.Value!)
                    .Must(map => !map.TryGetValue(locale, out var val) || val is null || val.Length <= 160)
                    .WithName($"name.{locale}")
                    .WithMessage($"The name.{locale} field must not exceed 160 characters.");
            }
        });

        _ = RuleFor(x => x.Category.Value)
            .NotEmpty().WithMessage("The category field is required.")
            .Must(GelatoRecipeCategories.IsValid).WithMessage("The selected category is invalid.");

        _ = RuleFor(x => x.Kind.Value)
            .NotEmpty().WithMessage("The kind field is required.")
            .Must(GelatoRecipeKinds.IsValid).WithMessage("The selected kind is invalid.");

        _ = RuleFor(x => x.BatchWeightGrams.Value)
            .GreaterThan(0m).LessThanOrEqualTo(1_000_000m)
            .When(x => x.BatchWeightGrams.Value.HasValue);

        _ = RuleFor(x => x.ServingPortionGrams.Value)
            .GreaterThan(0m).LessThanOrEqualTo(2_000m)
            .When(x => x.ServingPortionGrams.Value.HasValue);

        _ = RuleFor(x => x.TubWeightGrams.Value)
            .GreaterThan(0m).LessThanOrEqualTo(20_000m)
            .When(x => x.TubWeightGrams.Value.HasValue);

        _ = RuleFor(x => x.OverrunPercent.Value)
            .InclusiveBetween(0m, 200m)
            .When(x => x.OverrunPercent.Value.HasValue);

        _ = RuleFor(x => x.Lines.Value)
            .NotNull().WithMessage("The lines field is required.")
            .Must(l => l is { Count: >= 1 and <= 200 }).WithMessage("The lines field must contain between 1 and 200 items.");

        _ = RuleForEach(x => x.Lines.Value).ChildRules(line =>
        {
            _ = line.RuleFor(l => l)
                .Must(l => l.IngredientId.HasValue || l.SubRecipeId.HasValue)
                .WithMessage("Each line must specify either ingredient_id or sub_recipe_id.")
                .Must(l => !(l.IngredientId.HasValue && l.SubRecipeId.HasValue))
                .WithMessage("A line cannot specify both ingredient_id and sub_recipe_id.");

            _ = line.RuleFor(l => l.Grams)
                .GreaterThan(0m)
                .LessThanOrEqualTo(1_000_000m);
        });
    }
}
