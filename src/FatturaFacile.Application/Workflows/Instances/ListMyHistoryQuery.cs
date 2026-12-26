// <copyright file="ListMyHistoryQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Workflows.Instances;

/// <summary>The decisions of the caller.</summary>
/// <param name="Grid">The grid request.</param>
/// <param name="Decision">An optional decision.</param>
/// <param name="From">An optional first day.</param>
/// <param name="To">An optional last day.</param>
/// <param name="PerPage">The page size as sent.</param>
public sealed record ListMyHistoryQuery(GridRequest Grid, string? Decision, string? From, string? To, string? PerPage)
    : IQuery<GridResult<WorkflowHistoryEntryDto>>;
