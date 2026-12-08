// <copyright file="GenerateItalianVatLipeCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.ItalianVat.Lipe;

/// <summary>
/// Rules of the LIPE generation.
/// </summary>
public sealed class GenerateItalianVatLipeCommandValidator : AbstractValidator<GenerateItalianVatLipeCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="GenerateItalianVatLipeCommandValidator"/> class.
    /// </summary>
    public GenerateItalianVatLipeCommandValidator()
    {
        _ = RuleFor(c => c.Year)
            .Cascade(CascadeMode.Stop)
            .NotNull().WithMessage("The year field is required.")
            .InclusiveBetween(ItalianVatLipeIdentifierValidator.FirstYear, ItalianVatLipeIdentifierValidator.LastYear).WithMessage("The year field must be between 2017 and 2100.")
            .OverridePropertyName("year");
        _ = RuleFor(c => c.Quarter)
            .Cascade(CascadeMode.Stop)
            .NotNull().WithMessage("The quarter field is required.")
            .InclusiveBetween(1, 4).WithMessage("The quarter field must be between 1 and 4.")
            .OverridePropertyName("quarter");
    }
}
