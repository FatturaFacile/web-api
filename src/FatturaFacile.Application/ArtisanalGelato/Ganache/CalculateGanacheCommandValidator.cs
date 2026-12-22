// <copyright file="CalculateGanacheCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.ArtisanalGelato.Ganache;

/// <summary>
/// Validates <see cref="CalculateGanacheCommand"/>.
/// </summary>
public sealed class CalculateGanacheCommandValidator : AbstractValidator<CalculateGanacheCommand>
{
    private static readonly string[] ChocolateTypes = ["dark", "milk", "white"];

    /// <summary>
    /// Initializes a new instance of the <see cref="CalculateGanacheCommandValidator"/> class.
    /// </summary>
    public CalculateGanacheCommandValidator()
    {
        _ = RuleFor(x => x.Code.Value).MaximumLength(48).When(x => x.Code.Value is not null);
        _ = RuleFor(x => x.BatchWeightGrams.Value)
            .GreaterThan(0m)
            .LessThanOrEqualTo(1_000_000m)
            .When(x => x.BatchWeightGrams.Value.HasValue);

        _ = RuleFor(x => x.Lines.Value)
            .Must(l => l is null || l.Count <= 200)
            .WithMessage("The lines may not have more than 200 items.");

        _ = RuleForEach(x => x.Lines.Value)
            .ChildRules(line => line.RuleFor(l => l.Grams).InclusiveBetween(0m, 1_000_000m))
            .When(x => x.Lines.Value is not null);

        _ = RuleFor(x => x.ChocolateType.Value)
            .Must(v => ChocolateTypes.Contains(v, StringComparer.Ordinal))
            .WithMessage("The selected chocolate_type is invalid.")
            .When(x => !string.IsNullOrEmpty(x.ChocolateType.Value));

        _ = RuleFor(x => x.CocoaButterPercent.Value)
            .InclusiveBetween(0m, 100m)
            .When(x => x.CocoaButterPercent.Value.HasValue);

        _ = RuleFor(x => x.CocoaMassPercent.Value)
            .InclusiveBetween(0m, 100m)
            .When(x => x.CocoaMassPercent.Value.HasValue);

        _ = RuleFor(x => x.Tempering.Value!)
            .ChildRules(t =>
            {
                _ = t.RuleFor(v => v.Melt).NotNull().InclusiveBetween(0m, 80m);
                _ = t.RuleFor(v => v.Cool).NotNull().InclusiveBetween(0m, 80m);
                _ = t.RuleFor(v => v.Work).NotNull().InclusiveBetween(0m, 80m);
            })
            .When(x => x.Tempering.Value is not null);
    }
}
