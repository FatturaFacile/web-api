// <copyright file="LineManagerQueueDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.ProjectManagement.Expenses;

namespace FatturaFacile.Application.ProjectManagement.Timesheets;

/// <summary>The weeks waiting for a line manager.</summary>
public sealed record LineManagerQueueDto
{
    /// <summary>Gets the weeks.</summary>
    public IReadOnlyList<InboxPeriodDto> Periods { get; init; } = [];

    /// <summary>Gets the submitted expense reports of the reports.</summary>
    public IReadOnlyList<ExpenseReportDto> ExpenseReports { get; init; } = [];
}
