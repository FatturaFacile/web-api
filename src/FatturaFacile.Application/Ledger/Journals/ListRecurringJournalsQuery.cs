// <copyright file="ListRecurringJournalsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Ledger.Journals;

/// <summary>
/// Lists the recurring journals by next run date (Laravel "RecurringJournalController@index").
/// </summary>
/// <param name="Grid">The grid request.</param>
/// <param name="Status">The status filter.</param>
public sealed record ListRecurringJournalsQuery(GridRequest Grid, string? Status) : IQuery<GridResult<RecurringJournalDto>>;
