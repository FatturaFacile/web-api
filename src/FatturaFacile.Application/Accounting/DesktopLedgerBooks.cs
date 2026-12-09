// <copyright file="DesktopLedgerBooks.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Accounting;
using FatturaFacile.Domain.Ledger;

namespace FatturaFacile.Application.Accounting;

/// <summary>
/// The conversion between the ledger book of the desktop prima nota screens and the ledger type of the module journal.
/// </summary>
public static class DesktopLedgerBooks
{
    /// <summary>
    /// Returns the ledger type of the module journal for a ledger book.
    /// </summary>
    /// <param name="book">The ledger book.</param>
    /// <returns>The ledger type (<see cref="JournalTypes.StatutoryLedger"/>, <see cref="JournalTypes.TaxLedger"/> or <see cref="JournalTypes.IfrsLedger"/>).</returns>
    public static string ToLedgerType(LedgerBook book) => book switch
    {
        LedgerBook.Tax => JournalTypes.TaxLedger,
        LedgerBook.Ifrs => JournalTypes.IfrsLedger,
        LedgerBook.Statutory => JournalTypes.StatutoryLedger,
        _ => JournalTypes.StatutoryLedger,
    };

    /// <summary>
    /// Returns the ledger book of a ledger type of the module journal (the management ledger and any unknown type read as the statutory book).
    /// </summary>
    /// <param name="ledgerType">The ledger type.</param>
    /// <returns>The ledger book.</returns>
    public static LedgerBook FromLedgerType(string? ledgerType) => ledgerType switch
    {
        JournalTypes.TaxLedger => LedgerBook.Tax,
        JournalTypes.IfrsLedger => LedgerBook.Ifrs,
        _ => LedgerBook.Statutory,
    };
}
