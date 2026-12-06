// <copyright file="GetRecurringJournalQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Ledger.Journals;

/// <summary>
/// Gets a recurring journal with its runs (Laravel "RecurringJournalController@show").
/// </summary>
/// <param name="Id">The recurring journal.</param>
public sealed record GetRecurringJournalQuery(Guid Id) : IQuery<RecurringJournalDto>;
