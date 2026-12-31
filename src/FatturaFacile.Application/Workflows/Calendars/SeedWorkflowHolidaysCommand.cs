// <copyright file="SeedWorkflowHolidaysCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Workflows.Calendars;

/// <summary>Writes the public holidays of a year into a calendar.</summary>
public sealed record SeedWorkflowHolidaysCommand : ICommand<WorkflowHolidaysWrittenDto>
{
    /// <summary>Gets the calendar.</summary>
    public Guid CalendarId { get; init; }

    /// <summary>Gets the country, "CH" or "IT".</summary>
    public Optional<string?> Country { get; init; }

    /// <summary>Gets the year.</summary>
    public Optional<int?> Year { get; init; }

    /// <summary>Gets the Swiss canton.</summary>
    public Optional<string?> Canton { get; init; }

    /// <summary>Gets the Italian city or "MM-DD" of the patron saint.</summary>
    public Optional<string?> PatronSaint { get; init; }
}
