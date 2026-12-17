// <copyright file="ExpiringContractDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.HumanResources.CrossBorder;

/// <summary>A contract close to its end.</summary>
public sealed record ExpiringContractDto
{
    /// <summary>Gets the contract.</summary>
    public Guid ContractId { get; init; }

    /// <summary>Gets the number.</summary>
    public string ContractNumber { get; init; } = string.Empty;

    /// <summary>Gets the employee.</summary>
    public Guid EmployeeId { get; init; }

    /// <summary>Gets the name.</summary>
    public string EmployeeName { get; init; } = string.Empty;

    /// <summary>Gets the end date.</summary>
    public DateOnly EndDate { get; init; }
}
