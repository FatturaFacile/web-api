// <copyright file="SaveGanacheSpecCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.ArtisanalGelato;
using FluentValidation;

namespace FatturaFacile.Application.ArtisanalGelato.Ganache;

/// <summary>
/// Validates <see cref="SaveGanacheSpecCommand"/>.
/// </summary>
public sealed class SaveGanacheSpecCommandValidator : AbstractValidator<SaveGanacheSpecCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="SaveGanacheSpecCommandValidator"/> class.
    /// </summary>
    public SaveGanacheSpecCommandValidator()
    {
        _ = RuleFor(x => x.ChocolateType.Value)
            .Must(GelatoChocolateTypes.IsValid)
            .WithMessage("The selected chocolate_type is invalid.")
            .When(x => x.ChocolateType.Value is not null);

        _ = RuleFor(x => x.CocoaButterPercent.Value)
            .InclusiveBetween(0m, 100m)
            .When(x => x.CocoaButterPercent.Value.HasValue);

        _ = RuleFor(x => x.CocoaMassPercent.Value)
            .InclusiveBetween(0m, 100m)
            .When(x => x.CocoaMassPercent.Value.HasValue);

        _ = When(x => x.Tempering.Value is not null, () =>
        {
            _ = RuleFor(x => x.Tempering.Value!.Melt)
                .NotNull().WithMessage("The tempering.melt field is required.")
                .InclusiveBetween(0m, 80m);

            _ = RuleFor(x => x.Tempering.Value!.Cool)
                .NotNull().WithMessage("The tempering.cool field is required.")
                .InclusiveBetween(0m, 80m);

            _ = RuleFor(x => x.Tempering.Value!.Work)
                .NotNull().WithMessage("The tempering.work field is required.")
                .InclusiveBetween(0m, 80m);
        });
    }
}
