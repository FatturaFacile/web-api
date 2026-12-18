// <copyright file="AttEmployeeDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Attendance;

/// <summary>The few fields of an employee that the clock shows.</summary>
public sealed record AttEmployeeDto
{
    /// <summary>Gets the id.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the number.</summary>
    public string EmployeeNumber { get; init; } = string.Empty;

    /// <summary>Gets the name.</summary>
    public string FullName { get; init; } = string.Empty;

    /// <summary>Gets the department.</summary>
    public Guid? DepartmentId { get; init; }
}
