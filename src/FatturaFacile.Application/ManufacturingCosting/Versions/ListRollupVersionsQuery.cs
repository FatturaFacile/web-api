// <copyright file="ListRollupVersionsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ManufacturingCosting.Versions;

/// <summary>Lists the versions, newest fiscal year first.</summary>
/// <param name="Grid">The grid request.</param>
/// <param name="FiscalYear">The fiscal year filter.</param>
/// <param name="Status">The status filter.</param>
public sealed record ListRollupVersionsQuery(GridRequest Grid, string? FiscalYear, string? Status) : IQuery<GridResult<RollupVersionDto>>;
