// <copyright file="ListRecurringCashItemsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Treasury.Forecasts;

/// <summary>
/// Lists the recurring cash items of the tenant, by next date.
/// </summary>
/// <param name="Grid">The grid request.</param>
public sealed record ListRecurringCashItemsQuery(GridRequest Grid) : IQuery<GridResult<RecurringCashItemDto>>;
