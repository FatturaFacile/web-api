// <copyright file="SignChildcareFamilyDocumentCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.Childcare;

/// <summary>Validates <see cref="SignChildcareFamilyDocumentCommand"/>.</summary>
public sealed class SignChildcareFamilyDocumentCommandValidator : AbstractValidator<SignChildcareFamilyDocumentCommand>
{
    /// <summary>Initializes a new instance of the <see cref="SignChildcareFamilyDocumentCommandValidator"/> class.</summary>
    public SignChildcareFamilyDocumentCommandValidator()
    {
        _ = RuleFor(x => x.SignedName).NotEmpty().MinimumLength(3).MaximumLength(150);
        _ = RuleFor(x => x.Accept).Equal(toCompare: true).WithMessage("The document must be accepted.");
    }
}
