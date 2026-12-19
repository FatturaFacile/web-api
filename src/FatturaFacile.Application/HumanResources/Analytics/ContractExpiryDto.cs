// <copyright file="ContractExpiryDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.HumanResources.Analytics;

/// <summary>A contract that is about to end.</summary>
public sealed record ContractExpiryDto
{
    /// <summary>Gets the contract.</summary>
    public Guid ContractId { get; init; }

    /// <summary>Gets the employee.</summary>
    public Guid EmployeeId { get; init; }

    /// <summary>Gets the full name of the employee.</summary>
    public string? FullName { get; init; }

    /// <summary>Gets the contract number.</summary>
    public string ContractNumber { get; init; } = string.Empty;

    /// <summary>Gets the type of contract.</summary>
    public string ContractType { get; init; } = string.Empty;

    /// <summary>Gets the day the contract ends.</summary>
    public DateOnly EndDate { get; init; }

    /// <summary>Gets the days from today.</summary>
    public int DaysRemaining { get; init; }
}
