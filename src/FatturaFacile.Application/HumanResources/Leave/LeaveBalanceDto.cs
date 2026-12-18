// <copyright file="LeaveBalanceDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.HumanResources.Leave;

/// <summary>A leave balance as returned to clients.</summary>
public sealed record LeaveBalanceDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the employee.</summary>
    public Guid EmployeeId { get; init; }

    /// <summary>Gets the name of the employee.</summary>
    public string? EmployeeName { get; init; }

    /// <summary>Gets the leave type.</summary>
    public Guid LeaveTypeId { get; init; }

    /// <summary>Gets the year.</summary>
    public int FiscalYear { get; init; }

    /// <summary>Gets the opening entitlement.</summary>
    public decimal EntitlementHours { get; init; }

    /// <summary>Gets the carried hours.</summary>
    public decimal CarryoverHours { get; init; }

    /// <summary>Gets the accrued hours.</summary>
    public decimal AccruedHours { get; init; }

    /// <summary>Gets the used hours.</summary>
    public decimal UsedHours { get; init; }

    /// <summary>Gets the reserved hours.</summary>
    public decimal PendingHours { get; init; }

    /// <summary>Gets the available hours.</summary>
    public decimal AvailableHours { get; init; }
}
