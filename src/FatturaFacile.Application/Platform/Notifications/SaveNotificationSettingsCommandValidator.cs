// <copyright file="SaveNotificationSettingsCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text.RegularExpressions;
using FatturaFacile.Application.Abstractions;
using FluentValidation;

namespace FatturaFacile.Application.Platform.Notifications;

/// <summary>The rules of <see cref="SaveNotificationSettingsCommand"/>.</summary>
public sealed partial class SaveNotificationSettingsCommandValidator : AbstractValidator<SaveNotificationSettingsCommand>
{
    /// <summary>Initializes a new instance of the <see cref="SaveNotificationSettingsCommandValidator"/> class.</summary>
    /// <param name="clock">The clock.</param>
    public SaveNotificationSettingsCommandValidator(IDateTimeProvider clock)
    {
        ArgumentNullException.ThrowIfNull(clock);
        _ = RuleFor(c => c.QuietStart).Must(IsTime).WithMessage("The time must use the format HH:mm.").OverridePropertyName("quiet_start");
        _ = RuleFor(c => c.QuietEnd).Must(IsTime).WithMessage("The time must use the format HH:mm.").OverridePropertyName("quiet_end");
        _ = RuleFor(c => c.Timezone).Must(v => v is null || TimeZoneInfo.TryFindSystemTimeZoneById(v, out _)).WithMessage("The time zone is invalid.").OverridePropertyName("timezone");
        _ = RuleFor(c => c.WhatsappNumber).Must(v => v is null || InternationalNumber.IsMatch(v)).WithMessage("The number must be in international format.").OverridePropertyName("whatsapp_number");
        _ = RuleFor(c => c.MutedUntil).Must(v => v is null || v.Value.UtcDateTime > clock.UtcNow).WithMessage("The date must be in the future.").OverridePropertyName("muted_until");
    }

    [GeneratedRegex(@"^\+[1-9][0-9]{7,14}\z", RegexOptions.None, 1000)]
    private static partial Regex InternationalNumber { get; }

    private static bool IsTime(string? value) =>
        value is null || TimeOnly.TryParseExact(value, "HH:mm", CultureInfo.InvariantCulture, DateTimeStyles.None, out _);
}
