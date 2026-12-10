// <copyright file="UpdateNotificationPreferencesCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Reports.Common;
using FatturaFacile.Domain.Reports;
using FluentValidation;

namespace FatturaFacile.Application.Reports.Preferences;

/// <summary>
/// Validates <see cref="UpdateNotificationPreferencesCommand"/>.
/// </summary>
public sealed class UpdateNotificationPreferencesCommandValidator : AbstractValidator<UpdateNotificationPreferencesCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="UpdateNotificationPreferencesCommandValidator"/> class.
    /// </summary>
    public UpdateNotificationPreferencesCommandValidator()
    {
        _ = RuleFor(c => c.Enabled).NotNull();
        _ = RuleFor(c => c.Frequency).NotEmpty().Must(value => value is null || ReportFrequencies.All.Contains(value, StringComparer.Ordinal))
            .WithMessage("The selected frequency is invalid.");
        _ = RuleFor(c => c.CustomCron).MaximumLength(NotificationPreference.CustomCronMaxLength);
        _ = RuleFor(c => c.CustomCron).NotEmpty().When(c => string.Equals(c.Frequency, ReportFrequencies.CustomCron, StringComparison.Ordinal))
            .WithMessage("The custom cron field is required when frequency is custom_cron.");
        _ = RuleFor(c => c.SendTime).NotEmpty().Matches(ReportPatterns.TimeOfDay).WithMessage("The send time field format is invalid.");
        _ = RuleFor(c => c.DayOfWeek).InclusiveBetween(0, 6);
        _ = RuleFor(c => c.DayOfMonth).InclusiveBetween(1, 31);
        _ = RuleFor(c => c.Language).NotEmpty().Must(value => value is null || ReportLanguages.Supported.Contains(value, StringComparer.Ordinal))
            .WithMessage("The selected language is invalid.");
        _ = RuleFor(c => c.IncludeDashboard).NotNull();
        _ = RuleFor(c => c.IncludeBilling).NotNull();
        _ = RuleFor(c => c.IncludeDeadlines).NotNull();
        _ = RuleFor(c => c.IncludeCrm).NotNull();
        _ = RuleFor(c => c.IncludeCalendar).NotNull();
        _ = RuleFor(c => c.IncludeInventory).NotNull();
        _ = RuleFor(c => c.IncludeSupport).NotNull();
        _ = RuleFor(c => c.IncludeNews).NotNull();
        _ = RuleFor(c => c.IncludeInsights).NotNull();
    }
}
