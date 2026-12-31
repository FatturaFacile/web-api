// <copyright file="UpdateWebhookEndpointCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.Integrations.Webhooks;

/// <summary>Validates <see cref="UpdateWebhookEndpointCommand"/>; the URL is checked by the handler, after the lookup.</summary>
public sealed class UpdateWebhookEndpointCommandValidator : AbstractValidator<UpdateWebhookEndpointCommand>
{
    /// <summary>Initializes a new instance of the <see cref="UpdateWebhookEndpointCommandValidator"/> class.</summary>
    public UpdateWebhookEndpointCommandValidator()
    {
        _ = RuleFor(c => c.Name)
            .Must(n => n is null || (!string.IsNullOrWhiteSpace(n) && n.Length <= WebhookFieldRules.NameMaxLength))
            .WithMessage("The name field must have between 1 and 100 characters.").OverridePropertyName("name");
        _ = RuleFor(c => c.Description).MaximumLength(WebhookFieldRules.DescriptionMaxLength)
            .WithMessage("The description field must not be greater than 500 characters.").OverridePropertyName("description");
        _ = RuleFor(c => c.Events).Must(e => e is null || e.Count > 0).WithMessage("The events field must have at least 1 item.")
            .OverridePropertyName("events");
        _ = RuleFor(c => c.Events).Custom((events, context) => WebhookFieldRules.CheckEvents(events, context.AddFailure));
        _ = RuleFor(c => c.PayloadVersion).Must(WebhookFieldRules.IsKnownVersion).WithMessage("The selected payload version is invalid.")
            .OverridePropertyName("payload_version");
    }
}
