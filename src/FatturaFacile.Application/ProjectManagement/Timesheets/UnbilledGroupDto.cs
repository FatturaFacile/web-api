// <copyright file="UnbilledGroupDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ProjectManagement.Timesheets;

/// <summary>The queue of one project and WBS node.</summary>
public sealed record UnbilledGroupDto
{
    /// <summary>Gets the customer.</summary>
    public Guid? ClientId { get; init; }

    /// <summary>Gets the customer name.</summary>
    public string? ClientName { get; init; }

    /// <summary>Gets the project.</summary>
    public Guid ProjectId { get; init; }

    /// <summary>Gets the project name.</summary>
    public string? ProjectName { get; init; }

    /// <summary>Gets the WBS node.</summary>
    public Guid? WbsNodeId { get; init; }

    /// <summary>Gets the WBS node title.</summary>
    public string? WbsName { get; init; }

    /// <summary>Gets the hours.</summary>
    public decimal Hours { get; init; }

    /// <summary>Gets the amount.</summary>
    public decimal Amount { get; init; }

    /// <summary>Gets the approved billable expenses, in the currency of their reports.</summary>
    public decimal ExpenseAmount { get; init; }

    /// <summary>Gets the entries.</summary>
    public IReadOnlyList<UnbilledEntryDto> Entries { get; init; } = [];
}
