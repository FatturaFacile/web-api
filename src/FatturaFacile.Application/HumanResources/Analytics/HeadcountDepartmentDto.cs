// <copyright file="HeadcountDepartmentDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.HumanResources.Analytics;

/// <summary>The people of a department.</summary>
public sealed record HeadcountDepartmentDto
{
    /// <summary>Gets the department; null for people without one.</summary>
    public Guid? DepartmentId { get; init; }

    /// <summary>Gets the name of the department.</summary>
    public string? DepartmentName { get; init; }

    /// <summary>Gets the number of people.</summary>
    public int Headcount { get; init; }
}
