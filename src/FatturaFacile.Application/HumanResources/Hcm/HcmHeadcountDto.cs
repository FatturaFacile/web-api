// <copyright file="HcmHeadcountDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.HumanResources.Hcm;

/// <summary>The headcount of the company today.</summary>
public sealed record HcmHeadcountDto
{
    /// <summary>Gets the employees in service.</summary>
    public int Total { get; init; }

    /// <summary>Gets the active employees.</summary>
    public int Active { get; init; }

    /// <summary>Gets the employees on probation.</summary>
    public int Probation { get; init; }

    /// <summary>Gets the employees on leave.</summary>
    public int OnLeave { get; init; }

    /// <summary>Gets the suspended employees.</summary>
    public int Suspended { get; init; }

    /// <summary>Gets the employees who left in the last 12 months.</summary>
    public int TerminatedLast12m { get; init; }

    /// <summary>Gets the employees by employment type.</summary>
    public IReadOnlyList<HcmCountDto> ByEmploymentType { get; init; } = [];

    /// <summary>Gets the largest departments.</summary>
    public IReadOnlyList<HcmDepartmentCountDto> ByDepartment { get; init; } = [];
}
