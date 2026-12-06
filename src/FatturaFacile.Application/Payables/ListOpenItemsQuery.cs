// <copyright file="ListOpenItemsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Payables;

/// <summary>
/// Lists the supplier open items of the supplier ledger with their cash-discount figures.
/// </summary>
/// <param name="Grid">The grid request.</param>
/// <param name="Filter">The raw filters.</param>
public sealed record ListOpenItemsQuery(GridRequest Grid, OpenItemsFilter Filter) : IQuery<GridResult<OpenItemDto>>;
