// <copyright file="LedgerEntryRequest.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Accounting;

/// <summary>
/// An automatic posting of a desktop workflow, to be booked by the <see cref="LedgerEntryWriter"/>.
/// </summary>
/// <param name="SourceType">The source document type, one of the sources of <see cref="Domain.Ledger.JournalTypes"/>.</param>
/// <param name="SourceId">The source document; unique per entry (a payment is booked per movement, not per invoice).</param>
/// <param name="Date">The posting date.</param>
/// <param name="Description">The description.</param>
/// <param name="Lines">The lines.</param>
public sealed record LedgerEntryRequest(
    string SourceType,
    Guid SourceId,
    DateTime Date,
    string Description,
    IReadOnlyList<LedgerEntryLine> Lines)
{
    /// <summary>
    /// Gets the number of the source document, if any.
    /// </summary>
    public string? DocumentNumber { get; init; }

    /// <summary>
    /// Gets the currency of the amounts; they are converted into the accounting currency when it differs.
    /// </summary>
    public string? Currency { get; init; }
}
