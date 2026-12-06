// <copyright file="ListPayableItemsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Payables;

/// <summary>
/// Lists the supplier open items with their cash-discount opportunity.
/// </summary>
/// <param name="Grid">The grid request.</param>
/// <param name="Filter">The raw filters.</param>
public sealed record ListPayableItemsQuery(GridRequest Grid, PayableItemsFilter Filter) : IQuery<GridResult<PayableItemDto>>;
