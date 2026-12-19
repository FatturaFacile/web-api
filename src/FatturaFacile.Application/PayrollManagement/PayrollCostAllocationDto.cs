// <copyright file="PayrollCostAllocationDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.PayrollManagement;

/// <summary>How the cost of a payroll run is charged to the cost centers of the employees.</summary>
public sealed record PayrollCostAllocationDto
{
    /// <summary>Gets the run.</summary>
    public Guid PayrollRunId { get; init; }

    /// <summary>Gets the calendar year.</summary>
    public int Year { get; init; }

    /// <summary>Gets the month (1-12).</summary>
    public int Month { get; init; }

    /// <summary>Gets the currency.</summary>
    public string Currency { get; init; } = string.Empty;

    /// <summary>Gets the rows, by code.</summary>
    public IReadOnlyList<PayrollCostAllocationRowDto> Rows { get; init; } = [];

    /// <summary>Gets the total cost of the run.</summary>
    public string TotalCost { get; init; } = "0.00";
}
