// <copyright file="ListCashPoolsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.FxHedging.CashPools;

/// <summary>Lists the group cash pool structures by name.</summary>
/// <param name="Grid">The paging and sorting of the grid.</param>
/// <param name="Filters">The filters.</param>
public sealed record ListCashPoolsQuery(GridRequest Grid, CashPoolFilters Filters) : IQuery<GridResult<CashPoolDto>>;
