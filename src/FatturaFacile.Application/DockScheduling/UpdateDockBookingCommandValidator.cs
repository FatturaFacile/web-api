// <copyright file="UpdateDockBookingCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.DockScheduling;

/// <summary>Validates <see cref="UpdateDockBookingCommand"/>.</summary>
public sealed class UpdateDockBookingCommandValidator : AbstractValidator<UpdateDockBookingCommand>
{
    /// <summary>Initializes a new instance of the <see cref="UpdateDockBookingCommandValidator"/> class.</summary>
    public UpdateDockBookingCommandValidator()
    {
        _ = RuleFor(c => c.Input).SetValidator(new DockBookingInputValidator()).OverridePropertyName("appointment");
    }
}
