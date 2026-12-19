// <copyright file="PayrollSimulatedLineDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.PayrollManagement;

/// <summary>A line of a payslip that is calculated without being stored.</summary>
public sealed record PayrollSimulatedLineDto
{
    /// <summary>Gets the wage type code.</summary>
    public string WageTypeCode { get; init; } = string.Empty;

    /// <summary>Gets the description.</summary>
    public string? Description { get; init; }

    /// <summary>Gets the kind of the line.</summary>
    public string Kind { get; init; } = string.Empty;

    /// <summary>Gets the quantity (hours or days).</summary>
    public string Quantity { get; init; } = "0.0000";

    /// <summary>Gets the rate of a unit.</summary>
    public string Rate { get; init; } = "0.0000";

    /// <summary>Gets the amount; deductions are negative.</summary>
    public string Amount { get; init; } = "0.00";
}
