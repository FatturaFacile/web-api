// <copyright file="ScheduleRtiPickupCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.ReturnableItems;

/// <summary>Validates a schedule.</summary>
public sealed class ScheduleRtiPickupCommandValidator : AbstractValidator<ScheduleRtiPickupCommand>
{
    /// <summary>Initializes a new instance of the <see cref="ScheduleRtiPickupCommandValidator"/> class.</summary>
    public ScheduleRtiPickupCommandValidator()
    {
        _ = RuleFor(c => c.Input.ScheduledFor).NotNull().OverridePropertyName("scheduled_for");
        _ = RuleFor(c => c.Input.RouteReference).MaximumLength(80).OverridePropertyName("route_reference");
    }
}
