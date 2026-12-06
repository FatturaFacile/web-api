// <copyright file="ManualJournalRequest.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Ledger.Journals;

/// <summary>
/// A journal written by hand (prima nota manuale), a recurring run or a posted template: the journal and the extra books it is posted
/// to.
/// </summary>
/// <param name="Journal">The journal to write in its own book.</param>
/// <param name="PostToLedgers">The books (codes "01", "02", "03" or "statutory", "tax", "ifrs") the same lines are also posted to.</param>
public sealed record ManualJournalRequest(JournalPostingRequest Journal, IReadOnlyList<string> PostToLedgers);
