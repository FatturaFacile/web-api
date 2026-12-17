// <copyright file="MarginSummaryDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ProjectManagement.Timesheets;

/// <summary>Revenue, cost and margin of the waiting entries.</summary>
public sealed record MarginSummaryDto
{
    /// <summary>Gets the billable charge.</summary>
    public decimal Revenue { get; init; }

    /// <summary>Gets the cost.</summary>
    public decimal Cost { get; init; }

    /// <summary>Gets the revenue less the cost.</summary>
    public decimal Margin { get; init; }
}
