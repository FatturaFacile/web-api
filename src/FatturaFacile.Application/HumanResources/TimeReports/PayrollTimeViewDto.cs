// <copyright file="PayrollTimeViewDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.HumanResources.TimeReports;

/// <summary>The working time as the payroll may read it, day by day.</summary>
public sealed record PayrollTimeViewDto
{
    /// <summary>Gets the user.</summary>
    public Guid EmployeeId { get; init; }

    /// <summary>Gets the first day.</summary>
    public string From { get; init; } = string.Empty;

    /// <summary>Gets the last day.</summary>
    public string To { get; init; } = string.Empty;

    /// <summary>Gets the days.</summary>
    public IReadOnlyList<PayrollTimeDayDto> Days { get; init; } = [];

    /// <summary>Gets the totals of the period.</summary>
    public PayrollTimeTotalsDto Totals { get; init; } = new();
}
