// <copyright file="CreateCalendarBindingCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.CollaborationWorkspace;
using FluentValidation;

namespace FatturaFacile.Application.CollaborationWorkspace;

/// <summary>Validates <see cref="CreateCalendarBindingCommand"/>.</summary>
public sealed class CreateCalendarBindingCommandValidator : AbstractValidator<CreateCalendarBindingCommand>
{
    /// <summary>Initializes a new instance of the <see cref="CreateCalendarBindingCommandValidator"/> class.</summary>
    public CreateCalendarBindingCommandValidator()
    {
        _ = RuleFor(c => c.Input.Provider).NotEmpty()
            .Must(p => string.Equals(p, CalendarProviders.MicrosoftOutlook, StringComparison.Ordinal) || string.Equals(p, CalendarProviders.GoogleCalendar, StringComparison.Ordinal)).OverridePropertyName("provider");
        _ = RuleFor(c => c.Input.ExternalCalendarId).NotEmpty().MaximumLength(CalendarSyncBinding.CalendarMaxLength).OverridePropertyName("external_calendar_id");
        _ = RuleFor(c => c.Input.ExternalCalendarName).MaximumLength(CalendarSyncBinding.CalendarMaxLength).OverridePropertyName("external_calendar_name");
        _ = RuleFor(c => c.Input.SyncDirection)
            .Must(d => d is null || string.Equals(d, CalendarSyncDirections.BiDirectional, StringComparison.Ordinal) || string.Equals(d, CalendarSyncDirections.ErpToCalendarOnly, StringComparison.Ordinal)).OverridePropertyName("sync_direction");
    }
}
