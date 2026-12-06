// <copyright file="RejectQuoteCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.Sales.Quotes;

/// <summary>
/// Validates <see cref="RejectQuoteCommand"/> (Laravel "RejectSalesQuoteRequest").
/// </summary>
public sealed class RejectQuoteCommandValidator : AbstractValidator<RejectQuoteCommand>
{
    /// <summary>
    /// The maximum length of the reason.
    /// </summary>
    public const int ReasonMaxLength = 1000;

    /// <summary>
    /// Initializes a new instance of the <see cref="RejectQuoteCommandValidator"/> class.
    /// </summary>
    public RejectQuoteCommandValidator()
    {
        _ = RuleFor(c => c.Reason)
            .MaximumLength(ReasonMaxLength)
            .WithMessage("The reason field must not be greater than 1000 characters.")
            .OverridePropertyName("reason");
    }
}
