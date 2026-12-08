// <copyright file="ParseCamt054CommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.SwissFiscal;

/// <summary>
/// Validates <see cref="ParseCamt054Command"/>.
/// </summary>
public sealed class ParseCamt054CommandValidator : AbstractValidator<ParseCamt054Command>
{
    /// <summary>The most characters accepted.</summary>
    public const int MaxLength = 5_000_000;

    /// <summary>
    /// Initializes a new instance of the <see cref="ParseCamt054CommandValidator"/> class.
    /// </summary>
    public ParseCamt054CommandValidator()
    {
        _ = RuleFor(c => c.Xml)
            .NotEmpty()
            .WithMessage("The xml field is required.")
            .MaximumLength(MaxLength)
            .WithMessage("The xml field must not be greater than 5000000 characters.")
            .OverridePropertyName("xml");
    }
}
