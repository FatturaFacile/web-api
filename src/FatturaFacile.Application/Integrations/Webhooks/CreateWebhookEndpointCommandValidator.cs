// <copyright file="CreateWebhookEndpointCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.Integrations.Webhooks;

/// <summary>Validates <see cref="CreateWebhookEndpointCommand"/>.</summary>
public sealed class CreateWebhookEndpointCommandValidator : AbstractValidator<CreateWebhookEndpointCommand>
{
    /// <summary>Initializes a new instance of the <see cref="CreateWebhookEndpointCommandValidator"/> class.</summary>
    /// <param name="gate">The URL checks.</param>
    public CreateWebhookEndpointCommandValidator(WebhookEndpointGate gate)
    {
        _ = RuleFor(c => c.Name).NotEmpty().WithMessage("The name field is required.")
            .MaximumLength(WebhookFieldRules.NameMaxLength).WithMessage("The name field must not be greater than 100 characters.")
            .OverridePropertyName("name");
        _ = RuleFor(c => c.Url).CustomAsync(async (url, context, cancellationToken) =>
        {
            if (await gate.UrlProblemAsync(url, cancellationToken).ConfigureAwait(false) is { } problem)
            {
                context.AddFailure("url", problem);
            }
        });
        _ = RuleFor(c => c.Description).MaximumLength(WebhookFieldRules.DescriptionMaxLength)
            .WithMessage("The description field must not be greater than 500 characters.").OverridePropertyName("description");
        _ = RuleFor(c => c.Events).NotEmpty().WithMessage("The events field is required.").OverridePropertyName("events");
        _ = RuleFor(c => c.Events).Custom((events, context) => WebhookFieldRules.CheckEvents(events, context.AddFailure));
        _ = RuleFor(c => c.PayloadVersion).Must(WebhookFieldRules.IsKnownVersion).WithMessage("The selected payload version is invalid.")
            .OverridePropertyName("payload_version");
    }
}
