// <copyright file="ListNoticesQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.DebtCollection.Notices;

/// <summary>Lists the dunning notices, newest first.</summary>
/// <param name="Grid">The paging and sorting of the grid.</param>
/// <param name="Filters">The filters.</param>
public sealed record ListNoticesQuery(GridRequest Grid, NoticeFilters Filters) : IQuery<GridResult<NoticeDto>>;
