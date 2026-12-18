// <copyright file="ListTimesheetsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using MediatR;

namespace FatturaFacile.Application.HumanResources.Timesheets;

/// <summary>Lists the timesheets, newest day first.</summary>
/// <param name="Grid">The grid request.</param>
public sealed record ListTimesheetsQuery(GridRequest Grid) : IRequest<GridResult<TimesheetDto>>;
