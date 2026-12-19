// <copyright file="TenureDepartmentDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.HumanResources.Analytics;

/// <summary>The average length of service of a department.</summary>
public sealed record TenureDepartmentDto
{
    /// <summary>Gets the department; null for people without one.</summary>
    public Guid? DepartmentId { get; init; }

    /// <summary>Gets the name of the department.</summary>
    public string? DepartmentName { get; init; }

    /// <summary>Gets the average length of service in years.</summary>
    public decimal? AverageTenureYears { get; init; }
}
