// <copyright file="PrintItalianVatRegisterCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.ItalianVat.Prints;

/// <summary>
/// Validates <see cref="PrintItalianVatRegisterCommand"/> (Laravel "DefinitivePrintRequest").
/// </summary>
public sealed class PrintItalianVatRegisterCommandValidator : AbstractValidator<PrintItalianVatRegisterCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="PrintItalianVatRegisterCommandValidator"/> class.
    /// </summary>
    public PrintItalianVatRegisterCommandValidator()
    {
        _ = RuleFor(c => c.Year)
            .Cascade(CascadeMode.Stop)
            .NotNull().WithMessage("The year field is required.")
            .InclusiveBetween(2000, 2100).WithMessage("The year field must be between 2000 and 2100.")
            .OverridePropertyName("year");
        _ = RuleFor(c => c.PeriodTo).NotNull().WithMessage("The period to field is required.").OverridePropertyName("period_to");
    }
}
