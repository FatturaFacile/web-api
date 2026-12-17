// <copyright file="ListInspectionsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using MediatR;

namespace FatturaFacile.Application.QualityMaintenance.Inspections;

/// <summary>Lists the inspections, newest first.</summary>
/// <param name="Grid">The grid request.</param>
/// <param name="Filters">The filters.</param>
public sealed record ListInspectionsQuery(GridRequest Grid, InspectionFilters Filters) : IRequest<GridResult<InspectionDto>>;
