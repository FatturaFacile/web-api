// <copyright file="ListTimeClosingsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using MediatR;

namespace FatturaFacile.Application.HumanResources.TimeRules;

/// <summary>Lists the monthly closings, latest month first.</summary>
/// <param name="Grid">The grid request.</param>
/// <param name="Year">Only the closings of this year, when it is set.</param>
public sealed record ListTimeClosingsQuery(GridRequest Grid, int? Year) : IRequest<GridResult<TimeClosingDto>>;
