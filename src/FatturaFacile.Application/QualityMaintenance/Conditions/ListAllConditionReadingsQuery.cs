// <copyright file="ListAllConditionReadingsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Application.QualityMaintenance.Assets;
using MediatR;

namespace FatturaFacile.Application.QualityMaintenance.Conditions;

/// <summary>Lists the readings of every asset, newest first.</summary>
/// <param name="Grid">The paging and sorting.</param>
/// <param name="Filters">The filters.</param>
public sealed record ListAllConditionReadingsQuery(GridRequest Grid, ConditionReadingFilters Filters) : IRequest<GridResult<ConditionReadingDto>>;
