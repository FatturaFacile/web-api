// <copyright file="ListHoldingsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.FxHedging.Securities;

/// <summary>Lists the securities positions by asset class and name.</summary>
/// <param name="Grid">The paging and sorting of the grid.</param>
/// <param name="Filters">The filters.</param>
public sealed record ListHoldingsQuery(GridRequest Grid, HoldingFilters Filters) : IQuery<GridResult<HoldingDto>>;
