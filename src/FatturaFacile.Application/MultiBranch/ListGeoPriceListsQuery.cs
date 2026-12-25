// <copyright file="ListGeoPriceListsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.MultiBranch;

/// <summary>Lists the geographic price lists by priority and code.</summary>
/// <param name="Grid">The grid request.</param>
/// <param name="Search">A part of the code or name.</param>
/// <param name="IsActive">Only active or inactive lists.</param>
/// <param name="CurrencyCode">Only this currency.</param>
public sealed record ListGeoPriceListsQuery(GridRequest Grid, string? Search, bool? IsActive, string? CurrencyCode) : IQuery<GridResult<GeoPriceListDto>>;
