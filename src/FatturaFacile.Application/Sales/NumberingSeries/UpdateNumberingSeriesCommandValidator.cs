// <copyright file="UpdateNumberingSeriesCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Sales;
using FluentValidation;

namespace FatturaFacile.Application.Sales.NumberingSeries;

/// <summary>
/// Validates <see cref="UpdateNumberingSeriesCommand"/> with the rules of Laravel "UpdateNumberingSeriesRequest".
/// </summary>
public sealed class UpdateNumberingSeriesCommandValidator : AbstractValidator<UpdateNumberingSeriesCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="UpdateNumberingSeriesCommandValidator"/> class.
    /// </summary>
    public UpdateNumberingSeriesCommandValidator()
    {
        _ = When(c => c.Prefix.HasValue, () =>
            RuleFor(c => c.Prefix.Value)
                .Must(NumberingSeriesRules.IsValidPrefix)
                .WithMessage("The prefix field format is invalid.")
                .OverridePropertyName("prefix"));

        _ = When(c => c.Padding.HasValue, () =>
            RuleFor(c => c.Padding.Value)
                .Cascade(CascadeMode.Stop)
                .NotNull()
                .WithMessage("The padding field must be an integer.")
                .InclusiveBetween(1, DocumentSequence.MaxPadding)
                .WithMessage("The padding field must be between 1 and 10.")
                .OverridePropertyName("padding"));

        _ = When(c => c.NextNumber.HasValue, () =>
            RuleFor(c => c.NextNumber.Value)
                .Cascade(CascadeMode.Stop)
                .NotNull()
                .WithMessage("The next number field must be an integer.")
                .InclusiveBetween(1, DocumentSequence.MaxNextNumber)
                .WithMessage("The next number field must be between 1 and 999999999.")
                .OverridePropertyName("next_number"));
    }
}
