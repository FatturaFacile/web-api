// <copyright file="ItalianVatAnnualPeriod.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ItalianVat.Annual;

/// <summary>
/// One final periodic settlement of the year, with two-decimal text amounts.
/// </summary>
/// <param name="SettlementId">The settlement.</param>
/// <param name="PeriodFrom">The first day.</param>
/// <param name="PeriodTo">The last day.</param>
/// <param name="OutputVat">The VAT due.</param>
/// <param name="InputVat">The VAT deducted.</param>
/// <param name="Interest">The interest.</param>
/// <param name="Payable">The amount to pay.</param>
/// <param name="IsPaid">Whether a positive amount was paid.</param>
public sealed record ItalianVatAnnualPeriod(
    Guid SettlementId,
    string PeriodFrom,
    string PeriodTo,
    string OutputVat,
    string InputVat,
    string Interest,
    string Payable,
    bool IsPaid);
