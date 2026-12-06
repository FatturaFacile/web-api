// <copyright file="ListCustomsTaricCodesQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Catalog.CustomsTaric;

/// <summary>
/// Lists the tariff codes by code with the grid protocol ("GET /api/v1/catalog/customs-taric-codes").
/// </summary>
/// <param name="Grid">The grid parameters ("per_page" defaults to 15).</param>
/// <param name="Search">Text searched in the code and the descriptions, when not blank.</param>
/// <param name="Level">Exact level filter, when not blank.</param>
/// <param name="IsActive">Filter on the active flag, when the parameter was sent.</param>
/// <param name="ValidOn">Keeps the codes valid on this date, when the parameter is a "Y-m-d" date.</param>
public sealed record ListCustomsTaricCodesQuery(GridRequest Grid, string? Search = null, string? Level = null, bool? IsActive = null, DateOnly? ValidOn = null)
    : IQuery<GridResult<CustomsTaricCodeDto>>;
