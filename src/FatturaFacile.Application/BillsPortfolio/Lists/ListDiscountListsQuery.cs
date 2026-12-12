// <copyright file="ListDiscountListsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.BillsPortfolio.Lists;

/// <summary>Lists the presentation lists, latest presentation first.</summary>
/// <param name="Grid">The paging and column filters.</param>
/// <param name="Filters">The filters.</param>
public sealed record ListDiscountListsQuery(GridRequest Grid, DiscountListFilters Filters) : IQuery<GridResult<DiscountListDto>>;
