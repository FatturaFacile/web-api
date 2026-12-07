// <copyright file="VatRegisterLineDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Ledger.TaxSettlements;

/// <summary>
/// A line of a VAT register: a posted line on a VAT account with the VAT data it carries.
/// </summary>
/// <param name="JournalEntryId">The journal.</param>
/// <param name="PostingDate">The posting date.</param>
/// <param name="EntryNumber">The number of the journal.</param>
/// <param name="LineNumber">The number of the line in the journal.</param>
/// <param name="AccountId">The VAT account.</param>
/// <param name="AccountCode">The code of the VAT account.</param>
/// <param name="Description">The description.</param>
/// <param name="VatCodeId">The VAT code.</param>
/// <param name="VatRate">The VAT rate in percent.</param>
/// <param name="VatTreatment">The VAT treatment.</param>
/// <param name="TaxableAmount">The taxable base, negative for a credit note.</param>
/// <param name="VatAmount">The VAT, negative for a credit note.</param>
public sealed record VatRegisterLineDto(
    Guid JournalEntryId,
    string PostingDate,
    string EntryNumber,
    int LineNumber,
    Guid AccountId,
    string AccountCode,
    string Description,
    Guid? VatCodeId,
    decimal? VatRate,
    string? VatTreatment,
    decimal TaxableAmount,
    decimal VatAmount);
