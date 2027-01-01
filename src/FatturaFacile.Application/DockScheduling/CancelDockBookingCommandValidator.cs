// <copyright file="CancelDockBookingCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.DockScheduling;

/// <summary>Validates <see cref="CancelDockBookingCommand"/>.</summary>
public sealed class CancelDockBookingCommandValidator : AbstractValidator<CancelDockBookingCommand>
{
    /// <summary>Initializes a new instance of the <see cref="CancelDockBookingCommandValidator"/> class.</summary>
    public CancelDockBookingCommandValidator()
    {
        _ = RuleFor(c => c.Reason).MaximumLength(500).OverridePropertyName("reason");
    }
}
