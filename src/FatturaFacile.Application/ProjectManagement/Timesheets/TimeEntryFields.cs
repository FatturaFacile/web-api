// <copyright file="TimeEntryFields.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ProjectManagement.Timesheets;

/// <summary>The fields a person states about an entry.</summary>
public sealed record TimeEntryFields
{
    /// <summary>Gets the day worked.</summary>
    public Optional<DateOnly?> WorkDate { get; init; }

    /// <summary>Gets the hours.</summary>
    public Optional<decimal?> HoursWorked { get; init; }

    /// <summary>Gets the overtime part.</summary>
    public Optional<decimal?> OvertimeHours { get; init; }

    /// <summary>Gets the task.</summary>
    public Optional<Guid?> TaskId { get; init; }

    /// <summary>Gets the role.</summary>
    public Optional<string?> Role { get; init; }

    /// <summary>Gets a value indicating whether the hours are billed.</summary>
    public Optional<bool?> IsBillable { get; init; }

    /// <summary>Gets the stated hourly cost, for managers only.</summary>
    public Optional<decimal?> CustomCostRate { get; init; }

    /// <summary>Gets the stated hourly charge, for managers only.</summary>
    public Optional<decimal?> CustomChargeRate { get; init; }

    /// <summary>Gets what was done.</summary>
    public Optional<string?> WorkSummary { get; init; }
}
