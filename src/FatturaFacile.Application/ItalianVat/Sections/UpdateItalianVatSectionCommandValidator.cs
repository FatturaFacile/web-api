// <copyright file="UpdateItalianVatSectionCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.UsTax;
using FatturaFacile.Domain.ItalianVat;
using FluentValidation;

namespace FatturaFacile.Application.ItalianVat.Sections;

/// <summary>
/// Validates <see cref="UpdateItalianVatSectionCommand"/>: a field that is sent cannot be null.
/// </summary>
public sealed class UpdateItalianVatSectionCommandValidator : AbstractValidator<UpdateItalianVatSectionCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="UpdateItalianVatSectionCommandValidator"/> class.
    /// </summary>
    public UpdateItalianVatSectionCommandValidator()
    {
        _ = When(c => c.Name.HasValue, () =>
            RuleFor(c => c.Name.Value)
                .Cascade(CascadeMode.Stop)
                .NotEmpty().WithMessage("The name field must be a string.")
                .AtMost(ItalianVatSection.NameMaxLength, "name")
                .OverridePropertyName("name"));
        _ = When(c => c.IsActive.HasValue, () =>
            RuleFor(c => c.IsActive.Value)
                .NotNull().WithMessage("The is active field must be true or false.")
                .OverridePropertyName("is_active"));
    }
}
