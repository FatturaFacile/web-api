// <copyright file="ListRetailZReportsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Application.PointOfSale;
using MediatR;

namespace FatturaFacile.Application.FiscalRetail;

/// <summary>Lists the Z reports, newest first.</summary>
/// <param name="Grid">The grid request.</param>
/// <param name="From">The first business day.</param>
/// <param name="To">The last business day.</param>
public sealed record ListRetailZReportsQuery(GridRequest Grid, string? From, string? To) : IRequest<GridResult<PosZReportDto>>;
