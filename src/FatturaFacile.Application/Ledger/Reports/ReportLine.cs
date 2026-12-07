// <copyright file="ReportLine.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Ledger.Reports;

/// <summary>
/// A posted journal line as the account ledger reads it, in the accounting currency.
/// </summary>
/// <param name="JournalEntryId">The journal.</param>
/// <param name="PostingDate">The posting date.</param>
/// <param name="EntryNumber">The entry number.</param>
/// <param name="JournalNumber">The progressive libro giornale number, once assigned.</param>
/// <param name="LineNumber">The number of the line in the journal.</param>
/// <param name="Description">The description of the line, or of the journal when the line has none.</param>
/// <param name="Debit">The debit.</param>
/// <param name="Credit">The credit.</param>
public sealed record ReportLine(Guid JournalEntryId, DateOnly PostingDate, string EntryNumber, int? JournalNumber, int LineNumber, string Description, decimal Debit, decimal Credit);
