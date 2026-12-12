// <copyright file="ListGradingInspectionsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Returns.Grading;

/// <summary>
/// Lists the grading inspections, the latest first ("GET /api/v1/returns/grading-inspections").
/// </summary>
/// <param name="Grid">The grid request (paging, sorting, column filters).</param>
/// <param name="Grade">Only the inspections with this grade.</param>
public sealed record ListGradingInspectionsQuery(GridRequest Grid, string? Grade) : IQuery<GridResult<ReturnGradingInspectionDto>>;
