// <copyright file="AbsenteeismCategoryDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.HumanResources.Analytics;

/// <summary>The approved leave of a category.</summary>
public sealed record AbsenteeismCategoryDto
{
    /// <summary>Gets the category of the leave type.</summary>
    public string Category { get; init; } = string.Empty;

    /// <summary>Gets a value indicating whether the leave is planned (vacation, rol, study) and so not an absence.</summary>
    public bool Planned { get; init; }

    /// <summary>Gets the days of leave in the range.</summary>
    public decimal Days { get; init; }
}
