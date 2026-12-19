// <copyright file="HeadcountAnalyticsDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.HumanResources.Analytics;

/// <summary>The people employed on a day, by department, contract type and employment type, with the month-end series.</summary>
public sealed record HeadcountAnalyticsDto
{
    /// <summary>Gets the day the people were counted.</summary>
    public DateOnly AsOf { get; init; }

    /// <summary>Gets the number of people.</summary>
    public int Total { get; init; }

    /// <summary>Gets the people by department, the largest first.</summary>
    public IReadOnlyList<HeadcountDepartmentDto> ByDepartment { get; init; } = [];

    /// <summary>Gets the people by type of contract.</summary>
    public IReadOnlyList<HeadcountContractTypeDto> ByContractType { get; init; } = [];

    /// <summary>Gets the people by employment type.</summary>
    public IReadOnlyList<HeadcountEmploymentTypeDto> ByEmploymentType { get; init; } = [];

    /// <summary>Gets the headcount at the end of each month.</summary>
    public IReadOnlyList<HeadcountPeriodDto> Series { get; init; } = [];
}
