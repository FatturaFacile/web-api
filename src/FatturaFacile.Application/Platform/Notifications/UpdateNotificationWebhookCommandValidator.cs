// <copyright file="UpdateNotificationWebhookCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.Platform.Notifications;

/// <summary>Validates <see cref="UpdateNotificationWebhookCommand"/>.</summary>
public sealed class UpdateNotificationWebhookCommandValidator : AbstractValidator<UpdateNotificationWebhookCommand>
{
    /// <summary>Initializes a new instance of the <see cref="UpdateNotificationWebhookCommandValidator"/> class.</summary>
    public UpdateNotificationWebhookCommandValidator()
    {
        _ = RuleFor(c => c.Name).NotEmpty().MaximumLength(120).When(c => c.Name is not null).OverridePropertyName("name");
        _ = RuleFor(c => c.Url).NotEmpty().MaximumLength(500).When(c => c.Url is not null).OverridePropertyName("url");
        _ = RuleForEach(c => c.EventKeys).NotEmpty().MaximumLength(100).OverridePropertyName("event_keys");
        _ = RuleFor(c => c.TimeoutSeconds).InclusiveBetween(1, 30).OverridePropertyName("timeout_seconds");
    }
}
