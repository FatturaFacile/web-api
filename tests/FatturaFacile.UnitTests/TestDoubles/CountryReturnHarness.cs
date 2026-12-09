// <copyright file="CountryReturnHarness.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.CountryReturns;
using FatturaFacile.Application.Ledger.GeneralLedgerBook;
using FatturaFacile.Application.Ledger.TaxSettlements;
using FatturaFacile.Domain.Ledger;

namespace FatturaFacile.UnitTests.TestDoubles;

/// <summary>
/// The national VAT return service and the general ledger reader on the VAT settlement harness: a 2026 journal harness with the VAT,
/// bank and expense accounts, the VAT settings pointing at them and helpers that post sales and purchases with their VAT data.
/// </summary>
public sealed class CountryReturnHarness
{
    /// <summary>
    /// Initializes a new instance of the <see cref="CountryReturnHarness"/> class.
    /// </summary>
    public CountryReturnHarness()
    {
        Returns = new CountryVatReturnService(Vat.Ledger.VatSettings, Vat.Reader, Vat.Journals.Currency, Vat.Accounts);
        Book = new GeneralLedgerReader(Vat.Journals.Lines, Vat.Journals.Entries, Vat.Ledger.Accounts, Vat.Ledger.Executor);
    }

    /// <summary>
    /// Gets the VAT settlement harness.
    /// </summary>
    public VatSettlementHarness Vat { get; } = new();

    /// <summary>
    /// Gets the general ledger harness.
    /// </summary>
    public LedgerHarness Ledger => Vat.Ledger;

    /// <summary>
    /// Gets the national VAT return service.
    /// </summary>
    public CountryVatReturnService Returns { get; }

    /// <summary>
    /// Gets the general ledger reader.
    /// </summary>
    public GeneralLedgerReader Book { get; }

    /// <summary>
    /// Builds a ledger line on a VAT account.
    /// </summary>
    /// <param name="date">The posting date.</param>
    /// <param name="credit">The credit.</param>
    /// <param name="debit">The debit.</param>
    /// <param name="taxableBase">The taxable base.</param>
    /// <param name="rate">The rate, or <see langword="null"/> for none.</param>
    /// <returns>The row.</returns>
    public static VatLedgerRow Row(DateOnly date, decimal credit, decimal debit, decimal taxableBase, decimal? rate) =>
        new(Guid.NewGuid(), date, "JE-1", 1, Guid.NewGuid(), "2200", "Line", debit, credit, null, taxableBase, rate, "standard");

    /// <summary>
    /// Builds figures from amounts by rate.
    /// </summary>
    /// <param name="output">The output amounts.</param>
    /// <param name="input">The input amounts.</param>
    /// <param name="configured">Whether the VAT accounts are configured.</param>
    /// <returns>The figures of March 2026.</returns>
    public static CountryVatFigures Figures(IReadOnlyList<VatRateAmount> output, IReadOnlyList<VatRateAmount> input, bool configured = true) =>
        new(new DateOnly(2026, 3, 1), new DateOnly(2026, 3, 31), output, input, configured);

    /// <summary>
    /// Builds a general ledger entry.
    /// </summary>
    /// <param name="date">The posting date.</param>
    /// <param name="account">The account code.</param>
    /// <param name="debit">The debit.</param>
    /// <param name="credit">The credit.</param>
    /// <returns>The entry.</returns>
    public static GeneralLedgerEntry Entry(DateOnly date, string account, decimal debit, decimal credit) =>
        new(Guid.NewGuid(), date, "JE-" + account, "sales_invoice", account, "Account " + account, "Line \"x\"", debit, credit);

    /// <summary>
    /// Posts a journal of two lines with a source document type.
    /// </summary>
    /// <param name="date">The posting date.</param>
    /// <param name="source">The source document type.</param>
    /// <param name="amount">The amount.</param>
    /// <returns>The journal.</returns>
    public Task<FatturaFacile.Application.Ledger.Journals.PostedJournal> PostFromAsync(DateOnly date, string? source, decimal amount)
    {
        var request = Vat.Journals.Request(date, amount) with { SourceDocumentType = source };
        return Vat.Journals.Posting.CreateAndPostAsync(request, Ledger.UserId, CancellationToken.None);
    }

    /// <summary>
    /// Posts a draft journal, which the general ledger does not list.
    /// </summary>
    /// <param name="date">The posting date.</param>
    /// <returns>The journal.</returns>
    public Task<FatturaFacile.Application.Ledger.Journals.PostedJournal> PostDraftAsync(DateOnly date) =>
        Vat.Journals.PostAsync(date, 10m, JournalStatuses.Draft);
}
