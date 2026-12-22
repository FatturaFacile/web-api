// <copyright file="ApprovePortalQuoteCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.Portal.Documents;

/// <summary>
/// Validates <see cref="ApprovePortalQuoteCommand"/>.
/// </summary>
public sealed class ApprovePortalQuoteCommandValidator : AbstractValidator<ApprovePortalQuoteCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="ApprovePortalQuoteCommandValidator"/> class.
    /// </summary>
    public ApprovePortalQuoteCommandValidator()
    {
        _ = RuleFor(x => x.SignerName)
            .NotEmpty()
            .MaximumLength(150);

        _ = RuleFor(x => x.Notes)
            .MaximumLength(1000)
            .When(x => x.Notes is not null);
    }
}
