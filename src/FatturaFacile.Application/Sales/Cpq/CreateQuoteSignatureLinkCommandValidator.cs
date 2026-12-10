// <copyright file="CreateQuoteSignatureLinkCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.Sales.Cpq;

/// <summary>
/// Validates <see cref="CreateQuoteSignatureLinkCommand"/> (Laravel "CreateSignatureLinkRequest").
/// </summary>
public sealed class CreateQuoteSignatureLinkCommandValidator : AbstractValidator<CreateQuoteSignatureLinkCommand>
{
    /// <summary>
    /// The longest validity of a link, in hours (90 days).
    /// </summary>
    public const int MaxValidityHours = 2160;

    /// <summary>
    /// Initializes a new instance of the <see cref="CreateQuoteSignatureLinkCommandValidator"/> class.
    /// </summary>
    public CreateQuoteSignatureLinkCommandValidator()
    {
        _ = RuleFor(c => c.Locale)
            .Cascade(CascadeMode.Stop)
            .NotEmpty()
            .WithMessage("The locale field is required.")
            .Must(CpqLocales.IsSupported)
            .WithMessage("The selected locale is invalid.")
            .OverridePropertyName("locale");
        _ = When(c => c.ValidityHours is not null, () =>
            RuleFor(c => c.ValidityHours)
                .Cascade(CascadeMode.Stop)
                .Must(hours => hours >= 1)
                .WithMessage("The validity hours field must be at least 1.")
                .Must(hours => hours <= MaxValidityHours)
                .WithMessage("The validity hours field must not be greater than 2160.")
                .OverridePropertyName("validity_hours"));
    }
}
