// <copyright file="HeadcountEmploymentTypeDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.HumanResources.Analytics;

/// <summary>The people of an employment type.</summary>
public sealed record HeadcountEmploymentTypeDto
{
    /// <summary>Gets the employment type.</summary>
    public string EmploymentType { get; init; } = string.Empty;

    /// <summary>Gets the number of people.</summary>
    public int Headcount { get; init; }
}
