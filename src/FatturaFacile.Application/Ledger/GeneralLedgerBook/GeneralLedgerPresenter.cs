// <copyright file="GeneralLedgerPresenter.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Ledger.GeneralLedgerBook;

/// <summary>
/// Presents the lines of the general ledger listing (Laravel "GeneralLedgerExportService::present", "totals" and "page").
/// </summary>
public static class GeneralLedgerPresenter
{
    /// <summary>
    /// The number of lines on a page when the request names none.
    /// </summary>
    public const int DefaultPerPage = 50;

    /// <summary>
    /// The most lines a page can have.
    /// </summary>
    public const int MaxPerPage = 500;

    /// <summary>
    /// Presents a line.
    /// </summary>
    /// <param name="entry">The line.</param>
    /// <param name="dateFormat">The date format: "iso" (default) or "european".</param>
    /// <returns>The line with its date in the format.</returns>
    public static GeneralLedgerEntryDto Present(GeneralLedgerEntry entry, string? dateFormat)
    {
        ArgumentNullException.ThrowIfNull(entry);
        return new GeneralLedgerEntryDto(
            entry.JournalEntryId,
            GeneralLedgerDateFormats.Format(entry.PostingDate, dateFormat),
            entry.EntryNumber,
            entry.Source,
            entry.AccountCode,
            entry.AccountName,
            entry.Description,
            entry.Debit,
            entry.Credit);
    }

    /// <summary>
    /// Adds up the lines.
    /// </summary>
    /// <param name="entries">The lines.</param>
    /// <returns>The count, the debit, the credit and the balance.</returns>
    public static GeneralLedgerTotalsDto Totals(IReadOnlyList<GeneralLedgerEntry> entries)
    {
        ArgumentNullException.ThrowIfNull(entries);
        var debit = entries.Sum(e => e.Debit);
        var credit = entries.Sum(e => e.Credit);
        return new GeneralLedgerTotalsDto(entries.Count, debit, credit, debit - credit);
    }

    /// <summary>
    /// Cuts a page out of the listing.
    /// </summary>
    /// <param name="entries">Every line of the listing.</param>
    /// <param name="pageNumber">The page number, from 1 (1 when absent).</param>
    /// <param name="perPage">The lines per page (50 when absent).</param>
    /// <param name="dateFormat">The date format.</param>
    /// <returns>The page with the totals of the whole listing.</returns>
    public static GeneralLedgerPageDto Page(IReadOnlyList<GeneralLedgerEntry> entries, int? pageNumber, int? perPage, string? dateFormat)
    {
        ArgumentNullException.ThrowIfNull(entries);
        var number = pageNumber ?? 1;
        var size = perPage ?? DefaultPerPage;
        var total = entries.Count;
        var slice = entries.Skip((number - 1) * size).Take(size).Select(e => Present(e, dateFormat)).ToList();
        var last = Math.Max(1, (int)Math.Ceiling(total / (double)size));
        return new GeneralLedgerPageDto(slice, Totals(entries), new GeneralLedgerPaginationDto(number, size, total, last));
    }
}
