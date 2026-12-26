// <copyright file="ListWebhookDeliveriesQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Integrations;
using FluentValidation;

namespace FatturaFacile.Application.Integrations.Webhooks;

/// <summary>Validates <see cref="ListWebhookDeliveriesQuery"/>.</summary>
public sealed class ListWebhookDeliveriesQueryValidator : AbstractValidator<ListWebhookDeliveriesQuery>
{
    private const int EventMaxLength = 100;

    private static readonly string[] Statuses =
        [WebhookDeliveryStatuses.Pending, WebhookDeliveryStatuses.Retrying, WebhookDeliveryStatuses.Succeeded, WebhookDeliveryStatuses.Dead];

    /// <summary>Initializes a new instance of the <see cref="ListWebhookDeliveriesQueryValidator"/> class.</summary>
    public ListWebhookDeliveriesQueryValidator()
    {
        _ = RuleFor(q => q.EndpointId).Must(id => string.IsNullOrEmpty(id) || Guid.TryParse(id, out _))
            .WithMessage("The endpoint id field must be a valid UUID.").OverridePropertyName("endpoint_id");
        _ = RuleFor(q => q.Status).Must(s => string.IsNullOrEmpty(s) || Statuses.Contains(s, StringComparer.Ordinal))
            .WithMessage("The selected status is invalid.").OverridePropertyName("status");
        _ = RuleFor(q => q.EventName).MaximumLength(EventMaxLength)
            .WithMessage("The event name field must not be greater than 100 characters.").OverridePropertyName("event_name");
    }
}
