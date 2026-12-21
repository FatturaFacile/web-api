// <copyright file="StartGelatoLotCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.ArtisanalGelato;
using FluentValidation;

namespace FatturaFacile.Application.ArtisanalGelato.Lots;

/// <summary>
/// Validates <see cref="StartGelatoLotCommand"/>.
/// </summary>
public sealed class StartGelatoLotCommandValidator : AbstractValidator<StartGelatoLotCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="StartGelatoLotCommandValidator"/> class.
    /// </summary>
    public StartGelatoLotCommandValidator()
    {
        _ = RuleFor(x => x.LotCode.Value).MaximumLength(48).When(x => x.LotCode.Value is not null);

        _ = RuleFor(x => x.Kind.Value)
            .NotEmpty().WithMessage("The kind field is required.")
            .Must(GelatoLotKinds.IsValid).WithMessage("The selected kind is invalid.");

        _ = RuleFor(x => x.Method.Value)
            .Must(GelatoLotMethods.IsValid)
            .WithMessage("The selected method is invalid.")
            .When(x => !string.IsNullOrEmpty(x.Method.Value));

        _ = RuleFor(x => x.Equipment.Value).MaximumLength(64).When(x => x.Equipment.Value is not null);
        _ = RuleFor(x => x.MixWeightGrams.Value).InclusiveBetween(0m, 1_000_000m).When(x => x.MixWeightGrams.Value.HasValue);
        _ = RuleFor(x => x.MixVolumeLiters.Value).InclusiveBetween(0m, 5000m).When(x => x.MixVolumeLiters.Value.HasValue);

        _ = RuleFor(x => x.Consumptions.Value)
            .Must(c => c is null || c.Count <= 100)
            .WithMessage("The consumptions may not have more than 100 items.");

        _ = RuleForEach(x => x.Consumptions.Value)
            .ChildRules(line =>
            {
                _ = line.RuleFor(l => l.RawLotCode).MaximumLength(64).When(l => l.RawLotCode is not null);
                _ = line.RuleFor(l => l.Grams).GreaterThan(0m).LessThanOrEqualTo(1_000_000m);
            })
            .When(x => x.Consumptions.Value is not null);
    }
}
