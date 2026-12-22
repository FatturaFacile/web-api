// <copyright file="ApproveMagicLinkQuoteCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.Portal.Documents;

/// <summary>
/// Validates <see cref="ApproveMagicLinkQuoteCommand"/>.
/// </summary>
public sealed class ApproveMagicLinkQuoteCommandValidator : AbstractValidator<ApproveMagicLinkQuoteCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="ApproveMagicLinkQuoteCommandValidator"/> class.
    /// </summary>
    public ApproveMagicLinkQuoteCommandValidator()
    {
        _ = RuleFor(x => x.SignerName)
            .NotEmpty()
            .MaximumLength(150);

        _ = RuleFor(x => x.Notes)
            .MaximumLength(1000)
            .When(x => x.Notes is not null);
    }
}
