// <copyright file="ParseReceiptQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.Mobile.Receipts;

/// <summary>
/// Validates <see cref="ParseReceiptQuery"/>.
/// </summary>
public sealed class ParseReceiptQueryValidator : AbstractValidator<ParseReceiptQuery>
{
    /// <summary>The longest text.</summary>
    public const int MaxTextLength = 10000;

    /// <summary>Initializes a new instance of the <see cref="ParseReceiptQueryValidator"/> class.</summary>
    public ParseReceiptQueryValidator()
    {
        _ = RuleFor(q => q.Text)
            .NotEmpty()
            .WithMessage("The text field is required.");
        _ = RuleFor(q => q.Text)
            .MaximumLength(MaxTextLength)
            .WithMessage("The text field must not be greater than 10000 characters.");
    }
}
