// <copyright file="ItalianVatAnnualDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ItalianVat.Annual;

/// <summary>
/// The annual VAT reconciliation, with two-decimal text amounts.
/// </summary>
/// <param name="Id">The identifier.</param>
/// <param name="Year">The year.</param>
/// <param name="Status">The status.</param>
/// <param name="Periods">The periodic settlements.</param>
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
/// <param name="IsReconciled">Whether the year reconciles.</param>
/// <param name="Diagnostics">Why it does not.</param>
/// <param name="FinalizedAt">When it was finalized.</param>
public sealed record ItalianVatAnnualDto(
    Guid Id,
    int Year,
    string Status,
    IReadOnlyList<ItalianVatAnnualPeriod> Periods,
    string TotalOutputVat,
    string TotalInputVat,
    int ProRataPercentage,
    string ProRataAdjustment,
    string PriorYearCredit,
    string InterestTotal,
    string PaidTotal,
    string AnnualDebit,
    string AnnualCredit,
    string LedgerBalance,
    string Difference,
    bool IsReconciled,
    IReadOnlyList<ItalianVatAnnualDiagnostic> Diagnostics,
    string? FinalizedAt);
