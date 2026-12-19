// <copyright file="PositionHeadcountDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.HumanResources.Analytics;

/// <summary>The budget and the people of a position.</summary>
public sealed record PositionHeadcountDto
{
    /// <summary>Gets the position.</summary>
    public Guid PositionId { get; init; }

    /// <summary>Gets the code.</summary>
    public string Code { get; init; } = string.Empty;

    /// <summary>Gets the title.</summary>
    public string Title { get; init; } = string.Empty;

    /// <summary>Gets the department.</summary>
    public Guid? DepartmentId { get; init; }

    /// <summary>Gets the budgeted headcount.</summary>
    public int Budget { get; init; }

    /// <summary>Gets the people employed in the position.</summary>
    public int Filled { get; init; }

    /// <summary>Gets the budgeted places not filled.</summary>
    public int Open { get; init; }

    /// <summary>Gets the open job postings of the position.</summary>
    public int OpenPostings { get; init; }
}
