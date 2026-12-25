// <copyright file="SyncGeoPriceOverridesCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.MultiBranch;

/// <summary>Validates <see cref="SyncGeoPriceOverridesCommand"/>.</summary>
public sealed class SyncGeoPriceOverridesCommandValidator : AbstractValidator<SyncGeoPriceOverridesCommand>
{
    /// <summary>Initializes a new instance of the <see cref="SyncGeoPriceOverridesCommandValidator"/> class.</summary>
    public SyncGeoPriceOverridesCommandValidator()
    {
        _ = RuleFor(c => c).Custom(static (command, context) =>
        {
            if (command.Overrides is null)
            {
                context.AddFailure("overrides", "The overrides field must be present.");
                return;
            }

            GeoPriceChecks.Overrides(context, command.Overrides);
        });
    }
}
