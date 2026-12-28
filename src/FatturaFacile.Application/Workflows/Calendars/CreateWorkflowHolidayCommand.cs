// <copyright file="CreateWorkflowHolidayCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Workflows.Calendars;

/// <summary>Adds a holiday; a day already listed is updated.</summary>
public sealed record CreateWorkflowHolidayCommand : ICommand<WorkflowHolidayDto>
{
    /// <summary>Gets the calendar.</summary>
    public Guid CalendarId { get; init; }

    /// <summary>Gets the day.</summary>
    public Optional<DateOnly?> HolidayDate { get; init; }

    /// <summary>Gets the name.</summary>
    public Optional<string?> Name { get; init; }

    /// <summary>Gets the kind.</summary>
    public Optional<string?> HolidayType { get; init; }

    /// <summary>Gets the region.</summary>
    public Optional<string?> Region { get; init; }
}
