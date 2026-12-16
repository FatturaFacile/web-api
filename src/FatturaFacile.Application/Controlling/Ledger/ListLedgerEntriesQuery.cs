// <copyright file="ListLedgerEntriesQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Controlling.Ledger;

/// <summary>Lists the analytical ledger, the latest posting first, a page at a time.</summary>
/// <param name="Grid">The grid request.</param>
/// <param name="Filter">The filters.</param>
public sealed record ListLedgerEntriesQuery(GridRequest Grid, LedgerEntryFilter Filter) : IQuery<GridResult<LedgerEntryDto>>;
