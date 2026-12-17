// <copyright file="MatrixCellDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ProjectManagement.Timesheets;

/// <summary>A cell of the grid.</summary>
public sealed record MatrixCellDto
{
    /// <summary>Gets the time entry.</summary>
    public Guid EntryId { get; init; }

    /// <summary>Gets the hours.</summary>
    public decimal Hours { get; init; }

    /// <summary>Gets what was done.</summary>
    public string? Description { get; init; }

    /// <summary>Gets the decision of the project manager.</summary>
    public string ApprovalStatus { get; init; } = string.Empty;

    /// <summary>Gets the billing state.</summary>
    public string BillingStatus { get; init; } = string.Empty;

    /// <summary>Gets the hourly cost.</summary>
    public decimal InternalCostRate { get; init; }

    /// <summary>Gets the hourly charge.</summary>
    public decimal ExternalBillingRate { get; init; }

    /// <summary>Gets a value indicating whether the cell can be changed.</summary>
    public bool IsEditable { get; init; }
}
