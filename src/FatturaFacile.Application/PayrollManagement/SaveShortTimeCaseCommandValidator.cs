// <copyright file="SaveShortTimeCaseCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.PayrollManagement;
using FluentValidation;

namespace FatturaFacile.Application.PayrollManagement;

/// <summary>Validates <see cref="SaveShortTimeCaseCommand"/>.</summary>
public sealed class SaveShortTimeCaseCommandValidator : AbstractValidator<SaveShortTimeCaseCommand>
{
    /// <summary>Initializes a new instance of the <see cref="SaveShortTimeCaseCommandValidator"/> class.</summary>
    public SaveShortTimeCaseCommandValidator()
    {
        _ = RuleFor(c => c).Custom((command, context) =>
        {
            if (string.IsNullOrEmpty(command.Kind.Value))
            {
                context.AddFailure("kind", "The kind field is required.");
            }
            else if (!PayrollShortTimeCaseKinds.All.Contains(command.Kind.Value, StringComparer.Ordinal))
            {
                context.AddFailure("kind", "The selected kind is invalid.");
            }

            if (string.IsNullOrEmpty(command.Cause.Value))
            {
                context.AddFailure("cause", "The cause field is required.");
            }
            else
            {
                PayrollSettingsRules.CheckText(command.Cause, "cause", 2000, context);
            }

            if (command.IsUrgent.HasValue && command.IsUrgent.Value is null)
            {
                context.AddFailure("is_urgent", "The is urgent field must be true or false.");
            }

            if (command.StartsOn.Value is null)
            {
                context.AddFailure("starts_on", "The starts on field is required.");
            }
            else if (command.EndsOn.Value is { } end && end < command.StartsOn.Value)
            {
                context.AddFailure("ends_on", "The ends on field must be a date after or equal to starts on.");
            }

            PayrollSettingsRules.CheckText(command.AuthorityReference, "authority_reference", 120, context);
        });
    }
}
