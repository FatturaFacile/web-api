// <copyright file="ListNumberingSeriesQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Sales.NumberingSeries;

/// <summary>
/// Lists the numbering series, newest fiscal year first ("GET /api/v1/invoicing/numbering-series").
/// </summary>
/// <param name="Grid">The grid parameters.</param>
/// <param name="DocumentType">The exact document type filter.</param>
/// <param name="FiscalYear">The exact fiscal year filter, as sent (validated by <see cref="ListNumberingSeriesQueryValidator"/>).</param>
public sealed record ListNumberingSeriesQuery(GridRequest Grid, string? DocumentType = null, string? FiscalYear = null)
    : IQuery<GridResult<NumberingSeriesDto>>;
