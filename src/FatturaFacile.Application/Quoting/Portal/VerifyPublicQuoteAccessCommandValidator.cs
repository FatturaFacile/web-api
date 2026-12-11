// <copyright file="VerifyPublicQuoteAccessCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.Quoting.Portal;

/// <summary>
/// Validates <see cref="VerifyPublicQuoteAccessCommand"/>.
/// </summary>
public sealed class VerifyPublicQuoteAccessCommandValidator : AbstractValidator<VerifyPublicQuoteAccessCommand>
{
    /// <summary>The longest PIN.</summary>
    public const int PinMaxLength = 12;

    /// <summary>
    /// Initializes a new instance of the <see cref="VerifyPublicQuoteAccessCommandValidator"/> class.
    /// </summary>
    public VerifyPublicQuoteAccessCommandValidator()
    {
        _ = RuleFor(c => c.Pin)
            .Cascade(CascadeMode.Stop)
            .NotEmpty()
            .WithMessage("The pin field is required.")
            .MaximumLength(PinMaxLength)
            .WithMessage("The pin field must not be greater than 12 characters.")
            .OverridePropertyName("pin");
    }
}
