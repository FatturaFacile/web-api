// <copyright file="SaveNotificationMatrixCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Platform;
using FluentValidation;

namespace FatturaFacile.Application.Platform.Notifications;

/// <summary>The rules of <see cref="SaveNotificationMatrixCommand"/>.</summary>
public sealed class SaveNotificationMatrixCommandValidator : AbstractValidator<SaveNotificationMatrixCommand>
{
    /// <summary>Initializes a new instance of the <see cref="SaveNotificationMatrixCommandValidator"/> class.</summary>
    public SaveNotificationMatrixCommandValidator()
    {
        _ = RuleFor(c => c.Preferences).NotEmpty().Must(p => p is null || p.Count <= 100).WithMessage("At most 100 preferences can be changed at once.").OverridePropertyName("preferences");
        _ = RuleForEach(c => c.Preferences).NotNull().ChildRules(item =>
        {
            _ = item.RuleFor(p => p.Channel).NotEmpty().Must(v => v is null || NotificationCatalog.Channels.Contains(v, StringComparer.Ordinal)).WithMessage("The selected channel is invalid.").OverridePropertyName("channel");
            _ = item.RuleFor(p => p.Category).NotEmpty().Must(v => v is null || NotificationCatalog.Categories.Contains(v, StringComparer.Ordinal)).WithMessage("The selected category is invalid.").OverridePropertyName("category");
            _ = item.RuleFor(p => p.Frequency).Must(v => v is null || NotificationCatalog.AcceptedFrequencies.Contains(v, StringComparer.Ordinal)).WithMessage("The selected frequency is invalid.").OverridePropertyName("frequency");
            _ = item.RuleFor(p => p.Enabled).NotNull().When(p => p.Frequency is null).OverridePropertyName("enabled");
        }).OverridePropertyName("preferences");
    }
}
