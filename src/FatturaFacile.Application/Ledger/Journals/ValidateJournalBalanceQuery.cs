// <copyright file="ValidateJournalBalanceQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Ledger.Journals;

/// <summary>
/// Checks whether the given lines balance without saving anything (Laravel "JournalEntryController@validateBalance").
/// </summary>
/// <param name="Lines">The lines.</param>
public sealed record ValidateJournalBalanceQuery(IReadOnlyList<BalanceLine> Lines) : IQuery<bool>;
