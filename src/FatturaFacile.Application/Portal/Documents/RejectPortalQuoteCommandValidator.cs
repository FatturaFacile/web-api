// <copyright file="RejectPortalQuoteCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.Portal.Documents;

/// <summary>
/// Validates <see cref="RejectPortalQuoteCommand"/>.
/// </summary>
public sealed class RejectPortalQuoteCommandValidator : AbstractValidator<RejectPortalQuoteCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="RejectPortalQuoteCommandValidator"/> class.
    /// </summary>
    public RejectPortalQuoteCommandValidator()
    {
        _ = RuleFor(x => x.Reason)
            .MaximumLength(1000)
            .When(x => x.Reason is not null);
    }
}
