// <copyright file="ListReceivableItemsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Sales.Receivables.Items;

/// <summary>
/// Lists the receivable items of the tenant.
/// </summary>
/// <param name="Grid">The grid request.</param>
/// <param name="Filter">The validated filters.</param>
public sealed record ListReceivableItemsQuery(GridRequest Grid, ReceivablesFilter Filter) : IQuery<GridResult<ReceivableItemDto>>;
