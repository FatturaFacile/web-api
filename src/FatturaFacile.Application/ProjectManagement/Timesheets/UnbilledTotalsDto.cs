// <copyright file="UnbilledTotalsDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ProjectManagement.Timesheets;

/// <summary>The totals of the billing queue.</summary>
public sealed record UnbilledTotalsDto
{
    /// <summary>Gets the hours.</summary>
    public decimal Hours { get; init; }

    /// <summary>Gets the amount.</summary>
    public decimal Amount { get; init; }

    /// <summary>Gets the expenses.</summary>
    public decimal Expenses { get; init; }
}
