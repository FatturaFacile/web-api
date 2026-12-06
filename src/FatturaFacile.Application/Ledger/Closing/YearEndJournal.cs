// <copyright file="YearEndJournal.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Ledger.Closing;

/// <summary>
/// A journal entry posted by the year-end closing: the closing entry of the result or the opening entry of the next year.
/// </summary>
/// <param name="Id">The journal identifier.</param>
/// <param name="EntryNumber">The entry number.</param>
/// <param name="LineCount">The number of lines.</param>
/// <param name="PostingDate">The posting date.</param>
public sealed record YearEndJournal(Guid Id, string EntryNumber, int LineCount, DateOnly PostingDate);
