// <copyright file="PayrollInputDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.PayrollManagement;

/// <summary>A variable input of the payroll of an employee in a month.</summary>
public sealed record PayrollInputDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the company.</summary>
    public Guid? TenantId { get; init; }

    /// <summary>Gets the employee.</summary>
    public Guid EmployeeId { get; init; }

    /// <summary>Gets the calendar year.</summary>
    public int Year { get; init; }

    /// <summary>Gets the month (1-12).</summary>
    public int Month { get; init; }

    /// <summary>Gets the wage type.</summary>
    public string WageTypeCode { get; init; } = string.Empty;

    /// <summary>Gets the quantity (hours or days), with four decimals.</summary>
    public string Quantity { get; init; } = "0.0000";

    /// <summary>Gets the rate of a unit, with four decimals.</summary>
    public string Rate { get; init; } = "0.0000";

    /// <summary>Gets the amount, with two decimals.</summary>
    public string Amount { get; init; } = "0.00";

    /// <summary>Gets the note.</summary>
    public string? Note { get; init; }

    /// <summary>Gets the moment the row was created.</summary>
    public DateTime? CreatedAt { get; init; }

    /// <summary>Gets the moment the row was last changed.</summary>
    public DateTime? UpdatedAt { get; init; }

    /// <summary>Gets a value indicating whether the row is shared by every company.</summary>
    public bool IsGeneric { get; init; }
}
