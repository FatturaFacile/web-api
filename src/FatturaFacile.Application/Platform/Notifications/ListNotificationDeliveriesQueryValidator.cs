// <copyright file="ListNotificationDeliveriesQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.Platform;
using FluentValidation;

namespace FatturaFacile.Application.Platform.Notifications;

/// <summary>Validates <see cref="ListNotificationDeliveriesQuery"/>.</summary>
public sealed class ListNotificationDeliveriesQueryValidator : AbstractValidator<ListNotificationDeliveriesQuery>
{
    /// <summary>Initializes a new instance of the <see cref="ListNotificationDeliveriesQueryValidator"/> class.</summary>
    public ListNotificationDeliveriesQueryValidator()
    {
        _ = RuleFor(q => q.Status).Must(s => s is null || NotificationDeliveryStatuses.All.Contains(s, StringComparer.Ordinal)).OverridePropertyName("status");
        _ = RuleFor(q => q.Channel).Must(c => c is null || string.Equals(c, NotificationCatalog.WebhookChannel, StringComparison.Ordinal) || NotificationCatalog.Channels.Contains(c, StringComparer.Ordinal)).OverridePropertyName("channel");
        _ = RuleFor(q => q.Page).GreaterThanOrEqualTo(1).OverridePropertyName("page");
        _ = RuleFor(q => q.PerPage).InclusiveBetween(1, GridRequest.MaxPerPage).OverridePropertyName("per_page");
    }
}
