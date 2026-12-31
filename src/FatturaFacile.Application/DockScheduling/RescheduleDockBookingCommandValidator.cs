// <copyright file="RescheduleDockBookingCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.DockScheduling;

/// <summary>Validates <see cref="RescheduleDockBookingCommand"/>.</summary>
public sealed class RescheduleDockBookingCommandValidator : AbstractValidator<RescheduleDockBookingCommand>
{
    /// <summary>Initializes a new instance of the <see cref="RescheduleDockBookingCommandValidator"/> class.</summary>
    public RescheduleDockBookingCommandValidator()
    {
        _ = RuleFor(c => c.ScheduledStartAt).NotNull().OverridePropertyName("scheduled_start_at");
    }
}
