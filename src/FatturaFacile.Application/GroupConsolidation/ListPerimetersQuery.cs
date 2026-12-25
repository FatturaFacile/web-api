// <copyright file="ListPerimetersQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.GroupConsolidation;

/// <summary>Lists the perimeters.</summary>
/// <param name="Grid">The grid request.</param>
/// <param name="FiscalYear">The fiscal year filter.</param>
/// <param name="Status">The status filter.</param>
public sealed record ListPerimetersQuery(GridRequest Grid, int? FiscalYear, string? Status)
    : IQuery<GridResult<PerimeterDto>>;
