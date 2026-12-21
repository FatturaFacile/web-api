// <copyright file="RejectMagicLinkQuoteCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.Portal.Documents;

/// <summary>
/// Validates <see cref="RejectMagicLinkQuoteCommand"/>.
/// </summary>
public sealed class RejectMagicLinkQuoteCommandValidator : AbstractValidator<RejectMagicLinkQuoteCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="RejectMagicLinkQuoteCommandValidator"/> class.
    /// </summary>
    public RejectMagicLinkQuoteCommandValidator()
    {
        _ = RuleFor(x => x.Reason)
            .MaximumLength(1000)
            .When(x => x.Reason is not null);
    }
}
