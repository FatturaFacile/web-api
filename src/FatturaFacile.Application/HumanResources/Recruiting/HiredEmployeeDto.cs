// <copyright file="HiredEmployeeDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.HumanResources.Recruiting;

/// <summary>The employee a hired candidate became.</summary>
public sealed record HiredEmployeeDto
{
    /// <summary>Gets the employee.</summary>
    public Guid EmployeeId { get; init; }

    /// <summary>Gets the employee number.</summary>
    public string EmployeeNumber { get; init; } = string.Empty;
}
