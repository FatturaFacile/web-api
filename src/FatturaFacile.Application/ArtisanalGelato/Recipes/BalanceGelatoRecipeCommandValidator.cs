// <copyright file="BalanceGelatoRecipeCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.ArtisanalGelato;
using FluentValidation;

namespace FatturaFacile.Application.ArtisanalGelato.Recipes;

/// <summary>
/// Validates <see cref="BalanceGelatoRecipeCommand"/>.
/// </summary>
public sealed class BalanceGelatoRecipeCommandValidator : AbstractValidator<BalanceGelatoRecipeCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="BalanceGelatoRecipeCommandValidator"/> class.
    /// </summary>
    public BalanceGelatoRecipeCommandValidator()
    {
        _ = RuleFor(x => x.Category.Value)
            .NotEmpty().WithMessage("The category field is required.")
            .Must(GelatoRecipeCategories.IsValid).WithMessage("The selected category is invalid.");

        _ = RuleFor(x => x)
            .Must(x => x.Lines.Value is not null || x.Targets.Value is not null)
            .WithName("lines")
            .WithMessage("Either lines or targets must be provided.");

        _ = RuleFor(x => x.Lines.Value)
            .Must(l => l is null || l.Count <= 200)
            .WithMessage("The lines field must not have more than 200 items.");

        _ = RuleForEach(x => x.Lines.Value).ChildRules(line =>
        {
            _ = line.RuleFor(l => l)
                .Must(l => l.IngredientId.HasValue || l.SubRecipeId.HasValue)
                .WithMessage("Each line must specify either ingredient_id or sub_recipe_id.");

            _ = line.RuleFor(l => l.Grams)
                .InclusiveBetween(0m, 1_000_000m);
        }).When(x => x.Lines.Value is not null);

        _ = RuleFor(x => x.OverrunPercent.Value)
            .InclusiveBetween(0m, 200m)
            .When(x => x.OverrunPercent.Value.HasValue);

        _ = RuleFor(x => x.MixDensity.Value)
            .GreaterThan(0m).LessThanOrEqualTo(3m)
            .When(x => x.MixDensity.Value.HasValue);

        _ = RuleFor(x => x.ServingPortionGrams.Value)
            .GreaterThan(0m).LessThanOrEqualTo(2_000m)
            .When(x => x.ServingPortionGrams.Value.HasValue);

        _ = RuleFor(x => x.TubWeightGrams.Value)
            .GreaterThan(0m).LessThanOrEqualTo(20_000m)
            .When(x => x.TubWeightGrams.Value.HasValue);

        _ = When(x => x.Targets.Value is not null, () =>
        {
            _ = RuleFor(x => x.Targets.Value!.Weight)
                .NotNull().WithMessage("The targets.weight field is required.")
                .GreaterThan(0m).LessThanOrEqualTo(1_000_000m);

            _ = RuleFor(x => x.Targets.Value!.Pod)
                .InclusiveBetween(0m, 1_000m)
                .When(x => x.Targets.Value!.Pod.HasValue);

            _ = RuleFor(x => x.Targets.Value!.Pac)
                .InclusiveBetween(0m, 1_000m)
                .When(x => x.Targets.Value!.Pac.HasValue);

            _ = RuleFor(x => x.Targets.Value!.TotalFat)
                .InclusiveBetween(0m, 100m)
                .When(x => x.Targets.Value!.TotalFat.HasValue);

            _ = RuleFor(x => x.Targets.Value!.Slng)
                .InclusiveBetween(0m, 100m)
                .When(x => x.Targets.Value!.Slng.HasValue);

            _ = RuleFor(x => x.Targets.Value!.TotalSolids)
                .InclusiveBetween(0m, 100m)
                .When(x => x.Targets.Value!.TotalSolids.HasValue);

            _ = RuleFor(x => x.Pool.Value)
                .NotNull().WithMessage("The pool field is required when targets are provided.")
                .Must(p => p is { Count: >= 1 and <= 60 })
                .WithMessage("The pool field must contain between 1 and 60 items.");

            _ = RuleForEach(x => x.Pool.Value).ChildRules(item =>
            {
                _ = item.RuleFor(i => i.IngredientId)
                    .NotNull().WithMessage("The ingredient_id field is required.");

                _ = item.RuleFor(i => i.MinGrams)
                    .GreaterThanOrEqualTo(0m)
                    .When(i => i.MinGrams.HasValue);

                _ = item.RuleFor(i => i.MaxGrams)
                    .GreaterThanOrEqualTo(0m)
                    .When(i => i.MaxGrams.HasValue);
            }).When(x => x.Pool.Value is not null);
        });
    }
}
