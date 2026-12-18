// <copyright file="LeaveAccrualPolicyFields.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.HumanResources.Leave;

/// <summary>The writable values of an accrual policy.</summary>
public abstract record LeaveAccrualPolicyFields
{
    /// <summary>Gets the leave type.</summary>
    public Optional<Guid?> LeaveTypeId { get; init; }

    /// <summary>Gets the code.</summary>
    public Optional<string?> Code { get; init; }

    /// <summary>Gets the name.</summary>
    public Optional<string?> Name { get; init; }

    /// <summary>Gets the employment type.</summary>
    public Optional<string?> EmploymentType { get; init; }

    /// <summary>Gets the yearly entitlement.</summary>
    public Optional<decimal?> AnnualEntitlementHours { get; init; }

    /// <summary>Gets the accrual frequency.</summary>
    public Optional<string?> AccrualFrequency { get; init; }

    /// <summary>Gets the proration flag.</summary>
    public Optional<bool?> ProrateByFte { get; init; }

    /// <summary>Gets the balance cap.</summary>
    public Optional<decimal?> MaxBalanceHours { get; init; }

    /// <summary>Gets the carry-over limit.</summary>
    public Optional<decimal?> MaxCarryoverHours { get; init; }

    /// <summary>Gets the first day of validity.</summary>
    public Optional<DateOnly?> ValidFrom { get; init; }

    /// <summary>Gets the last day of validity.</summary>
    public Optional<DateOnly?> ValidTo { get; init; }

    /// <summary>Gets the active flag.</summary>
    public Optional<bool?> IsActive { get; init; }

    /// <summary>Gets the source of the entitlement.</summary>
    public Optional<string?> SourceReference { get; init; }
}
