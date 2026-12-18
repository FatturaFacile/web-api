// <copyright file="ListWipRunsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ProjectManagement.Wip;

/// <summary>Lists the work in progress valuation runs, the latest period first.</summary>
public sealed record ListWipRunsQuery : IQuery<GridResult<WipRunDto>>
{
    /// <summary>Gets the grid request.</summary>
    public required GridRequest Grid { get; init; }

    /// <summary>Gets the period end to filter on (Y-m-d).</summary>
    public string? PeriodEndDate { get; init; }

    /// <summary>Gets the project to filter on.</summary>
    public string? ProjectId { get; init; }
}
