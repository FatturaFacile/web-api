// <copyright file="UpdateProfileLocaleCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.LocalizationAdmin;

/// <summary>Validates <see cref="UpdateProfileLocaleCommand"/>.</summary>
public sealed class UpdateProfileLocaleCommandValidator : AbstractValidator<UpdateProfileLocaleCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="UpdateProfileLocaleCommandValidator"/> class.
    /// </summary>
    public UpdateProfileLocaleCommandValidator()
    {
        _ = RuleFor(c => c.Locale).NotEmpty().Must(LocaleCodes.IsSupported).WithMessage("The locale is not supported.").OverridePropertyName("locale");
    }
}
