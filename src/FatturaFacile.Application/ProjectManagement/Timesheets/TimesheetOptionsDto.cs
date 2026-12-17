// <copyright file="TimesheetOptionsDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ProjectManagement.Timesheets;

/// <summary>The pickers of the timesheet and expense screens.</summary>
public sealed record TimesheetOptionsDto
{
    /// <summary>Gets the open projects.</summary>
    public IReadOnlyList<OptionProjectDto> Projects { get; init; } = [];

    /// <summary>Gets the activity types.</summary>
    public IReadOnlyList<CodeOptionDto> ActivityTypes { get; init; } = [];

    /// <summary>Gets the expense currencies.</summary>
    public IReadOnlyList<string> Currencies { get; init; } = [];

    /// <summary>Gets the expense categories.</summary>
    public IReadOnlyList<CodeOptionDto> ExpenseCategories { get; init; } = [];

    /// <summary>Gets the mileage rate of the first currency.</summary>
    public decimal DefaultMileageRate { get; init; }

    /// <summary>Gets the mileage rate by currency.</summary>
    public IReadOnlyDictionary<string, decimal> DefaultMileageRates { get; init; } = new Dictionary<string, decimal>(StringComparer.Ordinal);
}
