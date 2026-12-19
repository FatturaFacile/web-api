// <copyright file="MarkAdvancePaidCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.Travel;

/// <summary>Validates <see cref="MarkAdvancePaidCommand"/>.</summary>
public sealed class MarkAdvancePaidCommandValidator : AbstractValidator<MarkAdvancePaidCommand>
{
    /// <summary>Initializes a new instance of the <see cref="MarkAdvancePaidCommandValidator"/> class.</summary>
    public MarkAdvancePaidCommandValidator()
    {
        _ = RuleFor(c => c).Custom((command, context) =>
        {
            if (command.PaidAt is null)
            {
                context.AddFailure("paid_at", "The paid at field is required.");
            }
        });
    }
}
