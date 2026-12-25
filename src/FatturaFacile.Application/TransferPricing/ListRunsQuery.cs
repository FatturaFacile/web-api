// <copyright file="ListRunsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.TransferPricing;

/// <summary>Lists the allocation runs of the active tenant.</summary>
/// <param name="Grid">The grid request.</param>
/// <param name="Status">The status filter.</param>
/// <param name="FiscalYear">The fiscal year filter.</param>
/// <param name="RunType">The run type filter.</param>
public sealed record ListRunsQuery(GridRequest Grid, string? Status, int? FiscalYear, string? RunType) : IQuery<GridResult<RunDto>>;
