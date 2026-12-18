// <copyright file="LeaveAccrualPolicyDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.HumanResources.Leave;

/// <summary>An accrual policy as returned to clients.</summary>
public sealed record LeaveAccrualPolicyDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the leave type.</summary>
    public Guid LeaveTypeId { get; init; }

    /// <summary>Gets the code.</summary>
    public string Code { get; init; } = string.Empty;

    /// <summary>Gets the name.</summary>
    public string Name { get; init; } = string.Empty;

    /// <summary>Gets the employment type.</summary>
    public string? EmploymentType { get; init; }

    /// <summary>Gets the yearly entitlement in hours.</summary>
    public decimal AnnualEntitlementHours { get; init; }

    /// <summary>Gets the accrual frequency.</summary>
    public string AccrualFrequency { get; init; } = string.Empty;

    /// <summary>Gets a value indicating whether the entitlement is prorated.</summary>
    public bool ProrateByFte { get; init; }

    /// <summary>Gets the balance cap.</summary>
    public decimal? MaxBalanceHours { get; init; }

    /// <summary>Gets the carry-over limit.</summary>
    public decimal? MaxCarryoverHours { get; init; }

    /// <summary>Gets the first day of validity.</summary>
    public DateOnly ValidFrom { get; init; }

    /// <summary>Gets the last day of validity.</summary>
    public DateOnly? ValidTo { get; init; }

    /// <summary>Gets a value indicating whether the policy is applied.</summary>
    public bool IsActive { get; init; }

    /// <summary>Gets the source of the entitlement.</summary>
    public string? SourceReference { get; init; }
}
