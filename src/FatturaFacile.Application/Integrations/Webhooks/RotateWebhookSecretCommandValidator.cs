// <copyright file="RotateWebhookSecretCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.Integrations.Webhooks;

/// <summary>Validates <see cref="RotateWebhookSecretCommand"/>.</summary>
public sealed class RotateWebhookSecretCommandValidator : AbstractValidator<RotateWebhookSecretCommand>
{
    /// <summary>Initializes a new instance of the <see cref="RotateWebhookSecretCommandValidator"/> class.</summary>
    public RotateWebhookSecretCommandValidator()
    {
        _ = RuleFor(c => c.OverlapHours)
            .Must(h => h is null or (>= 0 and <= WebhookPolicy.MaxSecretOverlapHours))
            .WithMessage("The overlap hours field must be between 0 and 168.").OverridePropertyName("overlap_hours");
    }
}
