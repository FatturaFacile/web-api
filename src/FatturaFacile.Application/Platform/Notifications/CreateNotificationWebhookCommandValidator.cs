// <copyright file="CreateNotificationWebhookCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.Platform.Notifications;

/// <summary>Validates <see cref="CreateNotificationWebhookCommand"/>.</summary>
public sealed class CreateNotificationWebhookCommandValidator : AbstractValidator<CreateNotificationWebhookCommand>
{
    /// <summary>Initializes a new instance of the <see cref="CreateNotificationWebhookCommandValidator"/> class.</summary>
    public CreateNotificationWebhookCommandValidator()
    {
        _ = RuleFor(c => c.Name).NotEmpty().MaximumLength(120).OverridePropertyName("name");
        _ = RuleFor(c => c.Url).NotEmpty().MaximumLength(500).OverridePropertyName("url");
        _ = RuleFor(c => c.Secret).Length(16, 120).When(c => c.Secret is not null).OverridePropertyName("secret");
        _ = RuleForEach(c => c.EventKeys).NotEmpty().MaximumLength(100).OverridePropertyName("event_keys");
        _ = RuleFor(c => c.TimeoutSeconds).InclusiveBetween(1, 30).OverridePropertyName("timeout_seconds");
    }
}
