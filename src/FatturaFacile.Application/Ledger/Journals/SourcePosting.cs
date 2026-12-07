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
public sealed record SourcePosting(
    string SourceType,
    Guid SourceId,
    DateOnly Date,
    string Description,
    IReadOnlyList<JournalPostingLine> Lines,
    string? DocumentNumber = null);
