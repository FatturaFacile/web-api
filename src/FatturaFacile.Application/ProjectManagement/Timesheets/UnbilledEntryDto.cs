// <copyright file="UnbilledEntryDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ProjectManagement.Timesheets;

/// <summary>An entry waiting for invoicing.</summary>
public sealed record UnbilledEntryDto
{
    /// <summary>Gets what the entry is: timesheet or expense.</summary>
    public string Type { get; init; } = "timesheet";

    /// <summary>Gets the time entry or expense line.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the category of an expense line.</summary>
    public string? CategoryCode { get; init; }

    /// <summary>Gets the person.</summary>
    public Guid EmployeeId { get; init; }

    /// <summary>Gets the date.</summary>
    public DateOnly Date { get; init; }

    /// <summary>Gets the hours.</summary>
    public decimal Hours { get; init; }

    /// <summary>Gets the hourly charge.</summary>
    public decimal Rate { get; init; }

    /// <summary>Gets the charge.</summary>
    public decimal Amount { get; init; }

    /// <summary>Gets what was done.</summary>
    public string? Description { get; init; }
}
