// <copyright file="TenureAnalyticsDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.HumanResources.Analytics;

/// <summary>The length of service of the people employed on a day.</summary>
public sealed record TenureAnalyticsDto
{
    /// <summary>Gets the day the people were counted.</summary>
    public DateOnly AsOf { get; init; }

    /// <summary>Gets the number of people.</summary>
    public int Employees { get; init; }

    /// <summary>Gets the average length of service of the people employed, in years.</summary>
    public decimal? AverageTenureYears { get; init; }

    /// <summary>Gets the average length of service of the people who left, in years.</summary>
    public decimal? AverageTenureLeaversYears { get; init; }

    /// <summary>Gets the people by length of service.</summary>
    public IReadOnlyList<TenureBucketDto> Distribution { get; init; } = [];

    /// <summary>Gets the average length of service by department.</summary>
    public IReadOnlyList<TenureDepartmentDto> ByDepartment { get; init; } = [];
}
