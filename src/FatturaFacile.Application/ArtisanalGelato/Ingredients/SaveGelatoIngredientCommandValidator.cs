// <copyright file="SaveGelatoIngredientCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.ArtisanalGelato;
using FluentValidation;

namespace FatturaFacile.Application.ArtisanalGelato.Ingredients;

/// <summary>
/// Validates <see cref="SaveGelatoIngredientCommand"/>.
/// </summary>
public sealed class SaveGelatoIngredientCommandValidator : AbstractValidator<SaveGelatoIngredientCommand>
{
    private static readonly string[] RequiredLocales = ["it", "de", "fr", "en"];

    /// <summary>
    /// Initializes a new instance of the <see cref="SaveGelatoIngredientCommandValidator"/> class.
    /// </summary>
    public SaveGelatoIngredientCommandValidator()
    {
        _ = RuleFor(x => x.Code.Value)
            .NotEmpty().WithMessage("The code field is required.")
            .MaximumLength(48);

        _ = RuleFor(x => x.Name.Value)
            .NotNull().WithMessage("The name field is required.");

        _ = RuleFor(x => x.Name.Value)
            .Custom((map, ctx) =>
            {
                if (map is null)
                {
                    return;
                }

                foreach (var locale in RequiredLocales)
                {
                    if (!map.TryGetValue(locale, out var text) || string.IsNullOrWhiteSpace(text))
                    {
                        ctx.AddFailure($"name.{locale}", $"The name.{locale} field is required.");
                    }
                    else if (text.Length > 160)
                    {
                        ctx.AddFailure($"name.{locale}", $"The name.{locale} field must not be greater than 160 characters.");
                    }
                }
            });

        _ = RuleFor(x => x.Category.Value)
            .NotEmpty().WithMessage("The category field is required.")
            .MaximumLength(24);

        _ = RuleFor(x => x.Pod.Value).InclusiveBetween(0m, 1000m).When(x => x.Pod.Value.HasValue);
        _ = RuleFor(x => x.Pac.Value).InclusiveBetween(0m, 1000m).When(x => x.Pac.Value.HasValue);
        _ = RuleFor(x => x.MilkFatPercent.Value).InclusiveBetween(0m, 100m).When(x => x.MilkFatPercent.Value.HasValue);
        _ = RuleFor(x => x.OtherFatPercent.Value).InclusiveBetween(0m, 100m).When(x => x.OtherFatPercent.Value.HasValue);
        _ = RuleFor(x => x.SlngPercent.Value).InclusiveBetween(0m, 100m).When(x => x.SlngPercent.Value.HasValue);
        _ = RuleFor(x => x.TotalSolidsPercent.Value).InclusiveBetween(0m, 100m).When(x => x.TotalSolidsPercent.Value.HasValue);
        _ = RuleFor(x => x.WaterPercent.Value).InclusiveBetween(0m, 100m).When(x => x.WaterPercent.Value.HasValue);
        _ = RuleFor(x => x.SugarPercent.Value).InclusiveBetween(0m, 100m).When(x => x.SugarPercent.Value.HasValue);
        _ = RuleFor(x => x.FiberPercent.Value).InclusiveBetween(0m, 100m).When(x => x.FiberPercent.Value.HasValue);
        _ = RuleFor(x => x.ProteinPercent.Value).InclusiveBetween(0m, 100m).When(x => x.ProteinPercent.Value.HasValue);
        _ = RuleFor(x => x.Brix.Value).InclusiveBetween(0m, 100m).When(x => x.Brix.Value.HasValue);
        _ = RuleFor(x => x.CocoaButterPercent.Value).InclusiveBetween(0m, 100m).When(x => x.CocoaButterPercent.Value.HasValue);
        _ = RuleFor(x => x.CocoaMassPercent.Value).InclusiveBetween(0m, 100m).When(x => x.CocoaMassPercent.Value.HasValue);
        _ = RuleFor(x => x.KcalPer100g.Value).InclusiveBetween(0m, 1000m).When(x => x.KcalPer100g.Value.HasValue);
        _ = RuleFor(x => x.CostPerKg.Value).InclusiveBetween(0m, 100_000m).When(x => x.CostPerKg.Value.HasValue);

        _ = RuleFor(x => x.SoluteClass.Value)
            .Must(GelatoSoluteClasses.IsValid)
            .WithMessage("The selected solute_class is invalid.")
            .When(x => !string.IsNullOrEmpty(x.SoluteClass.Value));

        _ = RuleForEach(x => x.Allergens.Value)
            .Must(GelatoAllergenCatalog.IsValid)
            .WithMessage("The selected allergen code is invalid.")
            .When(x => x.Allergens.Value is not null);

        _ = RuleFor(x => x.StockUnitGrams.Value)
            .GreaterThan(0m)
            .LessThanOrEqualTo(100_000_000m)
            .When(x => x.StockUnitGrams.Value.HasValue);
    }
}
