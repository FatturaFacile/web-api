// <copyright file="ListPerDiemRatesQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using MediatR;

namespace FatturaFacile.Application.Travel;

/// <summary>Lists the per-diem rate table, latest year first.</summary>
/// <param name="Grid">The grid request.</param>
/// <param name="Jurisdiction">The jurisdiction to narrow to.</param>
/// <param name="Year">The year to narrow to.</param>
/// <param name="Scope">The scope to narrow to.</param>
public sealed record ListPerDiemRatesQuery(GridRequest Grid, string? Jurisdiction, int? Year, string? Scope) : IRequest<GridResult<TravelPerDiemRateDto>>;
