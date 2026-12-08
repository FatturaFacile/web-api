// <copyright file="SaveItalianVatProRataCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.ItalianVat.Deduction;

/// <summary>
/// Rules of the pro-rata body.
/// </summary>
public sealed class SaveItalianVatProRataCommandValidator : AbstractValidator<SaveItalianVatProRataCommand>
{
    /// <summary>The largest amount of the column (15 digits, 2 decimals).</summary>
    public const decimal Largest = 9_999_999_999_999.99m;

    /// <summary>
    /// Initializes a new instance of the <see cref="SaveItalianVatProRataCommandValidator"/> class.
    /// </summary>
    public SaveItalianVatProRataCommandValidator()
    {
        _ = RuleFor(c => c.DeductibleOperations)
            .Cascade(CascadeMode.Stop)
            .NotNull().WithMessage("The deductible operations field is required.")
            .GreaterThanOrEqualTo(0m).WithMessage("The deductible operations field must be at least 0.")
            .LessThanOrEqualTo(Largest).WithMessage("The deductible operations field is too large.")
            .OverridePropertyName("deductible_operations");
        _ = RuleFor(c => c.TotalOperations)
            .Cascade(CascadeMode.Stop)
            .NotNull().WithMessage("The total operations field is required.")
            .GreaterThanOrEqualTo(0m).WithMessage("The total operations field must be at least 0.")
            .LessThanOrEqualTo(Largest).WithMessage("The total operations field is too large.")
            .OverridePropertyName("total_operations");
    }
}
