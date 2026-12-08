// <copyright file="ItalianVatAnnualResult.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ItalianVat.Annual;

/// <summary>
/// The annual result of the summary, as text.
/// </summary>
/// <param name="TotalOutputVat">The VAT due.</param>
/// <param name="TotalInputVat">The VAT deducted.</param>
/// <param name="ProRataPercentage">The pro-rata percentage.</param>
/// <param name="ProRataAdjustment">The pro-rata adjustment.</param>
/// <param name="PriorYearCredit">The credit of the previous year.</param>
/// <param name="InterestTotal">The interest.</param>
/// <param name="PaidTotal">The payments.</param>
/// <param name="AnnualDebit">The VAT still due.</param>
/// <param name="AnnualCredit">The VAT credit.</param>
/// <param name="LedgerBalance">The ledger balance.</param>
/// <param name="Difference">The difference with the ledger.</param>
public sealed record ItalianVatAnnualResult(
    string TotalOutputVat,
    string TotalInputVat,
    string ProRataPercentage,
    string ProRataAdjustment,
    string PriorYearCredit,
    string InterestTotal,
    string PaidTotal,
    string AnnualDebit,
    string AnnualCredit,
    string LedgerBalance,
    string Difference);
