// <copyright file="ListQuotesQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.CustomFields;
using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Sales.Quotes;

/// <summary>
/// Lists the quotes ("GET /api/v1/sales/quotes"): newest document date first unless the grid sorts differently.
/// </summary>
/// <param name="Grid">The grid parameters.</param>
/// <param name="Status">The exact status filter, when any.</param>
/// <param name="CustomFields">The custom field filters and sort.</param>
public sealed record ListQuotesQuery(GridRequest Grid, string? Status = null, CustomFieldListQuery? CustomFields = null) : IQuery<GridResult<QuoteDto>>;
