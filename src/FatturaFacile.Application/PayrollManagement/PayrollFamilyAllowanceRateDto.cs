// <copyright file="PayrollFamilyAllowanceRateDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.PayrollManagement;

/// <summary>The monthly family allowances of a canton from a date, as returned to clients.</summary>
public sealed record PayrollFamilyAllowanceRateDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the company, none for a shared row.</summary>
    public Guid? TenantId { get; init; }

    /// <summary>Gets the canton code.</summary>
    public string Canton { get; init; } = string.Empty;

    /// <summary>Gets the first day of validity.</summary>
    public DateOnly ValidFrom { get; init; }

    /// <summary>Gets the monthly child allowance with two decimals.</summary>
    public string ChildAllowance { get; init; } = "0.00";

    /// <summary>Gets the monthly education allowance with two decimals.</summary>
    public string EducationAllowance { get; init; } = "0.00";

    /// <summary>Gets the moment the row was created.</summary>
    public DateTime? CreatedAt { get; init; }

    /// <summary>Gets the moment the row was last changed.</summary>
    public DateTime? UpdatedAt { get; init; }

    /// <summary>Gets a value indicating whether the row is shared by every company.</summary>
    public bool IsGeneric { get; init; }
}
