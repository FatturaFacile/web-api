// <copyright file="CheckItalianVatPlafondQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.ItalianVat.Registers;
using FluentValidation;

namespace FatturaFacile.Application.ItalianVat.Plafond;

/// <summary>
/// Validates <see cref="CheckItalianVatPlafondQuery"/>.
/// </summary>
public sealed class CheckItalianVatPlafondQueryValidator : AbstractValidator<CheckItalianVatPlafondQuery>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="CheckItalianVatPlafondQueryValidator"/> class.
    /// </summary>
    public CheckItalianVatPlafondQueryValidator()
    {
        _ = RuleFor(q => q.ContactId).NotNull().WithMessage("The contact id field is required.").OverridePropertyName("contact_id");
        _ = RuleFor(q => q.Date).NotNull().WithMessage("The date field is required.").OverridePropertyName("date");
        _ = RuleFor(q => q.Amount)
            .Cascade(CascadeMode.Stop)
            .NotNull().WithMessage("The amount field is required.")
            .GreaterThan(0m).WithMessage("The amount field must be greater than 0.")
            .LessThanOrEqualTo(RecordItalianVatEntryCommandValidator.MaxAmount).WithMessage("The amount field is too large.")
            .OverridePropertyName("amount");
    }
}
