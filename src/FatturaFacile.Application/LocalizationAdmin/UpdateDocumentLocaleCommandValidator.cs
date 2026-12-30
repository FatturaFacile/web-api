// <copyright file="UpdateDocumentLocaleCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.LocalizationAdmin;

/// <summary>Validates <see cref="UpdateDocumentLocaleCommand"/>.</summary>
public sealed class UpdateDocumentLocaleCommandValidator : AbstractValidator<UpdateDocumentLocaleCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="UpdateDocumentLocaleCommandValidator"/> class.
    /// </summary>
    public UpdateDocumentLocaleCommandValidator()
    {
        _ = RuleFor(c => c.Locale).NotEmpty().Must(LocaleCodes.IsSupported).WithMessage("The locale is not supported.").OverridePropertyName("locale");
    }
}
