// <copyright file="RejectPublicQuoteCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.Quoting.Portal;

/// <summary>
/// Validates <see cref="RejectPublicQuoteCommand"/>.
/// </summary>
public sealed class RejectPublicQuoteCommandValidator : AbstractValidator<RejectPublicQuoteCommand>
{
    /// <summary>The shortest reason.</summary>
    public const int ReasonMinLength = 3;

    /// <summary>The longest reason.</summary>
    public const int ReasonMaxLength = 2000;

    /// <summary>
    /// Initializes a new instance of the <see cref="RejectPublicQuoteCommandValidator"/> class.
    /// </summary>
    public RejectPublicQuoteCommandValidator()
    {
        _ = RuleFor(c => c.Reason)
            .Cascade(CascadeMode.Stop)
            .NotEmpty()
            .WithMessage("The reason field is required.")
            .MinimumLength(ReasonMinLength)
            .WithMessage("The reason field must be at least 3 characters.")
            .MaximumLength(ReasonMaxLength)
            .WithMessage("The reason field must not be greater than 2000 characters.")
            .OverridePropertyName("reason");
    }
}
