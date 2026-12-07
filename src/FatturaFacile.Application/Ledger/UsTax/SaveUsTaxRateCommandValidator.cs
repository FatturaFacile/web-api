// <copyright file="SaveUsTaxRateCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Ledger;
using FluentValidation;

namespace FatturaFacile.Application.Ledger.UsTax;

/// <summary>
/// Validates <see cref="SaveUsTaxRateCommand"/> (Laravel "UsTaxController@storeRate" and "updateRate"): the rate (between 0 and 25),
/// the first day (required on creation) and, on creation, a last day that is not before the first. On an update the periods are
/// compared with the stored rate by the handler.
/// </summary>
public sealed class SaveUsTaxRateCommandValidator : AbstractValidator<SaveUsTaxRateCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="SaveUsTaxRateCommandValidator"/> class.
    /// </summary>
    public SaveUsTaxRateCommandValidator()
    {
        _ = When(c => c.RateId is null || c.RatePercent.HasValue, () =>
            RuleFor(c => c.RatePercent.Value)
                .Cascade(CascadeMode.Stop)
                .NotNull()
                .WithMessage("The rate percent field is required.")
                .InclusiveBetween(0m, UsTaxRate.MaxRatePercent)
                .WithMessage("The rate percent field must be between 0 and 25.")
                .OverridePropertyName("rate_percent"));
        _ = When(c => c.RateId is null || c.EffectiveFrom.HasValue, () =>
            RuleFor(c => c.EffectiveFrom.Value)
                .NotNull()
                .WithMessage("The effective from field is required.")
                .OverridePropertyName("effective_from"));
        _ = When(c => c.RateId is null, () =>
            RuleFor(c => c.EffectiveTo.Value)
                .Must((command, to) => to is null || command.EffectiveFrom.Value is not { } from || to >= from)
                .WithMessage("The effective to field must be a date after or equal to effective from.")
                .OverridePropertyName("effective_to"));
        _ = RuleFor(c => c.AppliesToShipping.Value)
            .NotNull()
            .When(c => c.AppliesToShipping.HasValue)
            .WithMessage("The applies to shipping field must be true or false.")
            .OverridePropertyName("applies_to_shipping");
    }
}
