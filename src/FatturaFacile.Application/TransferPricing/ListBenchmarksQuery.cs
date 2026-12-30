// <copyright file="ListBenchmarksQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.TransferPricing;

/// <summary>Lists the shared and own benchmark studies, newest year first.</summary>
/// <param name="Grid">The grid request.</param>
/// <param name="FiscalYear">Only this year.</param>
/// <param name="ServiceCategory">Only this service category.</param>
/// <param name="ProfitLevelIndicator">Only this indicator.</param>
/// <param name="JurisdictionAxis">Only this axis.</param>
public sealed record ListBenchmarksQuery(GridRequest Grid, int? FiscalYear, string? ServiceCategory, string? ProfitLevelIndicator, string? JurisdictionAxis)
    : IQuery<GridResult<BenchmarkDto>>;
