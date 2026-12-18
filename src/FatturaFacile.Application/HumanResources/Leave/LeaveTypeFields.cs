// <copyright file="LeaveTypeFields.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.HumanResources.Leave;

/// <summary>The writable values of a leave type.</summary>
public abstract record LeaveTypeFields
{
    /// <summary>Gets the code.</summary>
    public Optional<string?> Code { get; init; }

    /// <summary>Gets the name.</summary>
    public Optional<string?> Name { get; init; }

    /// <summary>Gets the category.</summary>
    public Optional<string?> Category { get; init; }

    /// <summary>Gets the paid flag.</summary>
    public Optional<bool?> IsPaid { get; init; }

    /// <summary>Gets the approval flag.</summary>
    public Optional<bool?> RequiresApproval { get; init; }

    /// <summary>Gets the certificate flag.</summary>
    public Optional<bool?> RequiresAttachment { get; init; }

    /// <summary>Gets the yearly entitlement.</summary>
    public Optional<decimal?> AnnualEntitlementHours { get; init; }

    /// <summary>Gets the accrual frequency.</summary>
    public Optional<string?> AccrualFrequency { get; init; }

    /// <summary>Gets the carry-over limit.</summary>
    public Optional<decimal?> MaxCarryoverHours { get; init; }

    /// <summary>Gets the active flag.</summary>
    public Optional<bool?> IsActive { get; init; }
}
