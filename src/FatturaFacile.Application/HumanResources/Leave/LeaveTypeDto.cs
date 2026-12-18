// <copyright file="LeaveTypeDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.HumanResources.Leave;

/// <summary>A leave type as returned to clients.</summary>
public sealed record LeaveTypeDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the code.</summary>
    public string Code { get; init; } = string.Empty;

    /// <summary>Gets the name.</summary>
    public string Name { get; init; } = string.Empty;

    /// <summary>Gets the category.</summary>
    public string Category { get; init; } = string.Empty;

    /// <summary>Gets a value indicating whether the absence is paid.</summary>
    public bool IsPaid { get; init; }

    /// <summary>Gets a value indicating whether a request waits for a decision.</summary>
    public bool RequiresApproval { get; init; }

    /// <summary>Gets a value indicating whether a certificate is expected.</summary>
    public bool RequiresAttachment { get; init; }

    /// <summary>Gets the yearly entitlement in hours.</summary>
    public decimal AnnualEntitlementHours { get; init; }

    /// <summary>Gets the accrual frequency.</summary>
    public string AccrualFrequency { get; init; } = string.Empty;

    /// <summary>Gets the carry-over limit in hours.</summary>
    public decimal MaxCarryoverHours { get; init; }

    /// <summary>Gets a value indicating whether the type is in use.</summary>
    public bool IsActive { get; init; }
}
