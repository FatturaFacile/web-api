// <copyright file="CountryVatReturnDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Ledger.CountryReturns;

/// <summary>
/// A national VAT return of a period, filled from the posted ledger lines on the VAT accounts.
/// </summary>
/// <param name="Country">The ISO country of the form.</param>
/// <param name="Form">The form: "ustva", "modelo-303", "modelo-390" or "ca3".</param>
/// <param name="From">The first day of the return, as "yyyy-MM-dd".</param>
/// <param name="To">The last day of the return, as "yyyy-MM-dd".</param>
/// <param name="Currency">The accounting currency.</param>
/// <param name="Boxes">The boxes of the form, in the order of the form.</param>
/// <param name="OutputVat">The output VAT of the period.</param>
/// <param name="InputVat">The deductible input VAT of the period.</param>
/// <param name="CreditBroughtForward">The credit of earlier periods that is set against the VAT due.</param>
/// <param name="Payable">The VAT to pay, zero when the period ends with a credit.</param>
/// <param name="Credit">The VAT credit of the period, zero when VAT is to be paid.</param>
/// <param name="Warnings">What the user should look at before filing the return.</param>
public sealed record CountryVatReturnDto(
    string Country,
    string Form,
    string From,
    string To,
    string Currency,
    IReadOnlyList<CountryVatReturnBoxDto> Boxes,
    decimal OutputVat,
    decimal InputVat,
    decimal CreditBroughtForward,
    decimal Payable,
    decimal Credit,
    IReadOnlyList<string> Warnings);
