// <copyright file="RevokeItalianVatDeclarationCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.ItalianVat.Plafond;

/// <summary>
/// Validates <see cref="RevokeItalianVatDeclarationCommand"/>.
/// </summary>
public sealed class RevokeItalianVatDeclarationCommandValidator : AbstractValidator<RevokeItalianVatDeclarationCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="RevokeItalianVatDeclarationCommandValidator"/> class.
    /// </summary>
    public RevokeItalianVatDeclarationCommandValidator()
    {
        _ = RuleFor(c => c.Reason).MaximumLength(200).WithMessage("The reason field must not be greater than 200 characters.").OverridePropertyName("reason");
    }
}
