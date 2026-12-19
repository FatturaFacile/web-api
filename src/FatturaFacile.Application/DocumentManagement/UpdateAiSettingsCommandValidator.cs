// <copyright file="UpdateAiSettingsCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.DocumentManagement;

/// <summary>Validates <see cref="UpdateAiSettingsCommand"/>.</summary>
public sealed class UpdateAiSettingsCommandValidator : AbstractValidator<UpdateAiSettingsCommand>
{
    /// <summary>Initializes a new instance of the <see cref="UpdateAiSettingsCommandValidator"/> class.</summary>
    public UpdateAiSettingsCommandValidator()
    {
        _ = RuleFor(c => c).Custom((command, context) =>
        {
            if (command.ExternalProvidersEnabled is null)
            {
                context.AddFailure("external_providers_enabled", "The external providers enabled field is required.");
            }
        });
    }
}
