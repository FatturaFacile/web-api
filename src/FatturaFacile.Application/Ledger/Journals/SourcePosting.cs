// <copyright file="SourcePosting.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Ledger.Journals;

/// <summary>
/// An entry that a document of another module asks the ledger to book (see <see cref="LedgerSourcePoster"/>).
/// </summary>
/// <param name="SourceType">The source document type, one of the sources of <see cref="Domain.Ledger.JournalTypes"/>.</param>
/// <param name="SourceId">The source document.</param>
/// <param name="Date">The posting date; the fiscal period is the one that contains it.</param>
/// <param name="Description">The description of the entry.</param>
/// <param name="Lines">The lines of the entry.</param>
/// <param name="DocumentNumber">The number of the source document, if any.</param>
/// <param name="EntryNumber">The entry number; a generated "JE-" number when not given.</param>
/// <param name="JournalType">The journal type.</param>
public sealed record SourcePosting(
    string SourceType,
    Guid SourceId,
    DateOnly Date,
    string Description,
    IReadOnlyList<JournalPostingLine> Lines,
    string? DocumentNumber = null,
    string? EntryNumber = null,
    string JournalType = Domain.Ledger.JournalTypes.Standard)
{
    private const int NumberSuffixLength = 10;

    /// <summary>
    /// Gets the ledger the entry is booked in; the statutory one unless stated.
    /// </summary>
    public string LedgerType { get; init; } = Domain.Ledger.JournalTypes.StatutoryLedger;

    /// <summary>
    /// Builds a random entry number with the prefix of a module, as Laravel does ("PAY-", "COMMISSION-").
    /// </summary>
    /// <param name="prefix">The prefix, without the separator.</param>
    /// <returns>The entry number.</returns>
    public static string NewEntryNumber(string prefix) =>
        prefix + "-" + Guid.NewGuid().ToString("N")[^NumberSuffixLength..].ToUpperInvariant();
}
