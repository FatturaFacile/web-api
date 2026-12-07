// <copyright file="VatLedgerRow.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Ledger.TaxSettlements;

/// <summary>
/// A posted line on a VAT account, with the VAT data the line carries.
/// </summary>
/// <param name="EntryId">The journal.</param>
/// <param name="PostingDate">The posting date.</param>
/// <param name="EntryNumber">The number of the journal.</param>
/// <param name="LineNumber">The number of the line in the journal.</param>
/// <param name="AccountId">The VAT account.</param>
/// <param name="AccountCode">The code of the account.</param>
/// <param name="Description">The description of the line, or of the journal when the line has none.</param>
/// <param name="Debit">The debit in the accounting currency.</param>
/// <param name="Credit">The credit in the accounting currency.</param>
/// <param name="VatCodeId">The VAT code of the line.</param>
/// <param name="VatBase">The taxable base of the line.</param>
/// <param name="VatRate">The VAT rate of the line in percent.</param>
/// <param name="VatTreatment">The VAT treatment of the line.</param>
public sealed record VatLedgerRow(
    Guid EntryId,
    DateOnly PostingDate,
    string EntryNumber,
    int LineNumber,
    Guid AccountId,
    string AccountCode,
    string Description,
    decimal Debit,
    decimal Credit,
    Guid? VatCodeId,
    decimal VatBase,
    decimal? VatRate,
    string? VatTreatment)
{
    /// <summary>
    /// Gets the VAT of a line on an output account: credits minus debits.
    /// </summary>
    public decimal OutputAmount => Credit - Debit;

    /// <summary>
    /// Gets the VAT of a line on an input account: debits minus credits.
    /// </summary>
    public decimal InputAmount => Debit - Credit;
}
