// <copyright file="UpdateDockSettingsCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.DockScheduling;

/// <summary>Validates <see cref="UpdateDockSettingsCommand"/>.</summary>
public sealed class UpdateDockSettingsCommandValidator : AbstractValidator<UpdateDockSettingsCommand>
{
    /// <summary>Initializes a new instance of the <see cref="UpdateDockSettingsCommandValidator"/> class.</summary>
    public UpdateDockSettingsCommandValidator()
    {
        _ = RuleFor(c => c.GracePeriodMinutes).InclusiveBetween(30, 480).OverridePropertyName("grace_period_minutes");
        _ = RuleFor(c => c.LateArrivalToleranceMinutes).InclusiveBetween(0, 240).OverridePropertyName("late_arrival_tolerance_minutes");
        _ = RuleFor(c => c.BookingLinkTtlHours).InclusiveBetween(1, 720).OverridePropertyName("booking_link_ttl_hours");
    }
}
