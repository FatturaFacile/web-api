// <copyright file="PostedJournal.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Ledger;

namespace FatturaFacile.Application.Ledger.Journals;

/// <summary>
/// A journal with its lines, as the posting service returns it.
/// </summary>
/// <param name="Entry">The journal.</param>
/// <param name="Lines">The lines by line number.</param>
public sealed record PostedJournal(JournalEntry Entry, IReadOnlyList<JournalLine> Lines);
