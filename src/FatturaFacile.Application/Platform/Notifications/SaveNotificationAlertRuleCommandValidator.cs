// <copyright file="SaveNotificationAlertRuleCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Platform;
using FluentValidation;

namespace FatturaFacile.Application.Platform.Notifications;

/// <summary>Validates <see cref="SaveNotificationAlertRuleCommand"/>.</summary>
public sealed class SaveNotificationAlertRuleCommandValidator : AbstractValidator<SaveNotificationAlertRuleCommand>
{
    private const decimal MaxThreshold = 999_999_999_999m;

    /// <summary>Initializes a new instance of the <see cref="SaveNotificationAlertRuleCommandValidator"/> class.</summary>
    public SaveNotificationAlertRuleCommandValidator()
    {
        _ = RuleFor(c => c.Name).NotEmpty().MaximumLength(160).OverridePropertyName("name");
        _ = RuleFor(c => c.Metric).NotEmpty().Must(m => NotificationAlertMetrics.All.Contains(m, StringComparer.Ordinal)).OverridePropertyName("metric");
        _ = RuleFor(c => c.Threshold).NotNull().InclusiveBetween(0m, MaxThreshold).OverridePropertyName("threshold");
        _ = RuleFor(c => c.Currency).Length(3).OverridePropertyName("currency");
        _ = RuleFor(c => c.Category).Must(c => c is null || NotificationCatalog.Categories.Contains(c, StringComparer.Ordinal)).OverridePropertyName("category");
        _ = RuleFor(c => c.RecipientUserIds).Must(ids => ids is null || ids.Count <= 50).OverridePropertyName("recipient_user_ids");
    }
}
