// <copyright file="PayrollWageTypeDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.PayrollManagement;

/// <summary>A wage type of the payroll.</summary>
public sealed record PayrollWageTypeDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the company (null for a shared row).</summary>
    public Guid? TenantId { get; init; }

    /// <summary>Gets the code.</summary>
    public string Code { get; init; } = string.Empty;

    /// <summary>Gets the name.</summary>
    public string Name { get; init; } = string.Empty;

    /// <summary>Gets the kind.</summary>
    public string Kind { get; init; } = string.Empty;

    /// <summary>Gets a value indicating whether the AHV contributions are due.</summary>
    public bool SubjectToAhv { get; init; }

    /// <summary>Gets a value indicating whether the ALV contribution is due.</summary>
    public bool SubjectToAlv { get; init; }

    /// <summary>Gets a value indicating whether the UVG premium is due.</summary>
    public bool SubjectToUvg { get; init; }

    /// <summary>Gets a value indicating whether the daily sickness allowance premium is due.</summary>
    public bool SubjectToKtg { get; init; }

    /// <summary>Gets a value indicating whether the pension fund contribution is due.</summary>
    public bool SubjectToBvg { get; init; }

    /// <summary>Gets a value indicating whether the withholding tax is due.</summary>
    public bool SubjectToWithholdingTax { get; init; }

    /// <summary>Gets a value indicating whether the wage type is an irregular payment.</summary>
    public bool IsIrregular { get; init; }

    /// <summary>Gets the box of the salary certificate.</summary>
    public string? CertificateBox { get; init; }

    /// <summary>Gets the position in the lists.</summary>
    public int SortOrder { get; init; }

    /// <summary>Gets a value indicating whether the wage type is part of the standard catalog.</summary>
    public bool IsSystem { get; init; }

    /// <summary>Gets a value indicating whether the wage type can be used.</summary>
    public bool IsActive { get; init; }

    /// <summary>Gets when the row was created.</summary>
    public DateTime? CreatedAt { get; init; }

    /// <summary>Gets when the row was last changed.</summary>
    public DateTime? UpdatedAt { get; init; }

    /// <summary>Gets a value indicating whether the row is shared by all companies.</summary>
    public bool IsGeneric { get; init; }
}
