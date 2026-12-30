// <copyright file="UpdateCalendarBindingCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.CollaborationWorkspace;
using FluentValidation;

namespace FatturaFacile.Application.CollaborationWorkspace;

/// <summary>Validates <see cref="UpdateCalendarBindingCommand"/>.</summary>
public sealed class UpdateCalendarBindingCommandValidator : AbstractValidator<UpdateCalendarBindingCommand>
{
    /// <summary>Initializes a new instance of the <see cref="UpdateCalendarBindingCommandValidator"/> class.</summary>
    public UpdateCalendarBindingCommandValidator()
    {
        _ = RuleFor(c => c.Input.SyncDirection)
            .Must(d => d is null || string.Equals(d, CalendarSyncDirections.BiDirectional, StringComparison.Ordinal) || string.Equals(d, CalendarSyncDirections.ErpToCalendarOnly, StringComparison.Ordinal))
            .OverridePropertyName("sync_direction");
    }
}
