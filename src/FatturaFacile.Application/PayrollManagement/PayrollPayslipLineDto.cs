// <copyright file="PayrollPayslipLineDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.PayrollManagement;

/// <summary>A line of a payslip.</summary>
public sealed record PayrollPayslipLineDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the company.</summary>
    public Guid? TenantId { get; init; }

    /// <summary>Gets the payslip.</summary>
    public Guid PayslipId { get; init; }

    /// <summary>Gets the wage type.</summary>
    public string WageTypeCode { get; init; } = string.Empty;

    /// <summary>Gets the description.</summary>
    public string? Description { get; init; }

    /// <summary>Gets the kind of the line.</summary>
    public string Kind { get; init; } = string.Empty;

    /// <summary>Gets the quantity, with four decimals.</summary>
    public string Quantity { get; init; } = "0.0000";

    /// <summary>Gets the rate of a unit, with four decimals.</summary>
    public string Rate { get; init; } = "0.0000";

    /// <summary>Gets the amount, with two decimals; deductions are negative.</summary>
    public string Amount { get; init; } = "0.00";

    /// <summary>Gets the box of the salary certificate.</summary>
    public string? CertificateBox { get; init; }

    /// <summary>Gets the position of the line.</summary>
    public int SortOrder { get; init; }

    /// <summary>Gets the moment the row was created.</summary>
    public DateTime? CreatedAt { get; init; }

    /// <summary>Gets the moment the row was last changed.</summary>
    public DateTime? UpdatedAt { get; init; }

    /// <summary>Gets a value indicating whether the row is shared by every company.</summary>
    public bool IsGeneric { get; init; }
}
