// <copyright file="ListQuotesQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Sales.Quotes;

/// <summary>
/// Lists the quotes ("GET /api/v1/sales/quotes"): newest document date first unless the grid sorts differently.
/// </summary>
/// <param name="Grid">The grid parameters.</param>
/// <param name="Status">The exact status filter, when any.</param>
public sealed record ListQuotesQuery(GridRequest Grid, string? Status = null) : IQuery<GridResult<QuoteDto>>;
