// <copyright file="ExpiringPermitDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.HumanResources.CrossBorder;

/// <summary>A permit close to its expiry.</summary>
public sealed record ExpiringPermitDto
{
    /// <summary>Gets the employee.</summary>
    public Guid EmployeeId { get; init; }

    /// <summary>Gets the name.</summary>
    public string EmployeeName { get; init; } = string.Empty;

    /// <summary>Gets the type.</summary>
    public string PermitType { get; init; } = string.Empty;

    /// <summary>Gets the expiry date.</summary>
    public DateOnly PermitExpiryDate { get; init; }
}
