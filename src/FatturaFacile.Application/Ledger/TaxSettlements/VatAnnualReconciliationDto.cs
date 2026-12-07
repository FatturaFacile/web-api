// <copyright file="VatAnnualReconciliationDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Ledger.TaxSettlements;

/// <summary>
/// The annual VAT reconciliation (Laravel "VatAnnualReconciliationService::reconcileYear"): the settlements of the year, the periods
/// that have none, and the VAT of the ledger against the VAT the settlements settled.
/// </summary>
/// <param name="Year">The year.</param>
/// <param name="Currency">The accounting currency.</param>
/// <param name="Periodicity">The periodicity of the VAT settings.</param>
/// <param name="ExpectedPeriods">The number of periods the year has with that periodicity.</param>
/// <param name="MissingPeriods">The numbers of the periods that have no settlement.</param>
/// <param name="Periods">The settlements of the year, oldest first.</param>
/// <param name="OutputVat">The output VAT of the settlements.</param>
/// <param name="InputVat">The input VAT of the settlements.</param>
/// <param name="PayableAmount">The amount to pay of the settlements.</param>
/// <param name="PaidAmount">The amount of the paid settlements.</param>
/// <param name="InterestAmount">The interest of the settlements.</param>
/// <param name="LedgerOutputVat">The output VAT posted in the ledger in the year.</param>
/// <param name="LedgerInputVat">The input VAT posted in the ledger in the year.</param>
/// <param name="OutputDifference">The ledger output VAT minus the output VAT the settlements settled.</param>
/// <param name="InputDifference">The ledger input VAT minus the input VAT the settlements settled.</param>
/// <param name="Reconciled">Whether no period is missing and the differences are nil.</param>
public sealed record VatAnnualReconciliationDto(
    int Year,
    string Currency,
    string Periodicity,
    int ExpectedPeriods,
    IReadOnlyList<int> MissingPeriods,
    IReadOnlyList<VatAnnualPeriodDto> Periods,
    decimal OutputVat,
    decimal InputVat,
    decimal PayableAmount,
    decimal PaidAmount,
    decimal InterestAmount,
    decimal LedgerOutputVat,
    decimal LedgerInputVat,
    decimal OutputDifference,
    decimal InputDifference,
    bool Reconciled);
