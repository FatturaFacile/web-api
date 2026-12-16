// <copyright file="ListEntriesQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.AnalyticalAccounting.Entries;

/// <summary>Lists the analytical entries, the most recent first, a page at a time, with their lines.</summary>
/// <param name="Grid">The grid request.</param>
/// <param name="Filter">The filters.</param>
public sealed record ListEntriesQuery(GridRequest Grid, EntryFilter Filter) : IQuery<GridResult<EntryDto>>;
