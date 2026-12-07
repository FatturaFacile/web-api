// <copyright file="VatAnnualPeriodDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Ledger;

namespace FatturaFacile.Application.Ledger.TaxSettlements;

/// <summary>
/// A settlement as a row of the annual VAT reconciliation.
/// </summary>
/// <param name="SettlementId">The settlement.</param>
/// <param name="SettlementPeriod">The label of the period.</param>
/// <param name="PeriodType">The periodicity.</param>
/// <param name="Period">The number of the month, quarter or half.</param>
/// <param name="PeriodFrom">The first day.</param>
/// <param name="PeriodTo">The last day.</param>
/// <param name="Status">The status.</param>
/// <param name="OutputVat">The output VAT.</param>
/// <param name="InputVat">The input VAT.</param>
/// <param name="NetVatPayable">The VAT payable of the period.</param>
/// <param name="NetVatCredit">The credit carried over.</param>
/// <param name="PayableAmount">The amount to pay.</param>
public sealed record VatAnnualPeriodDto(
    Guid SettlementId,
    string SettlementPeriod,
    string PeriodType,
    int Period,
    string PeriodFrom,
    string PeriodTo,
    string Status,
    decimal OutputVat,
    decimal InputVat,
    decimal NetVatPayable,
    decimal NetVatCredit,
    decimal PayableAmount)
{
    /// <summary>
    /// Builds the row of a settlement.
    /// </summary>
    /// <param name="settlement">The settlement.</param>
    /// <returns>The row.</returns>
    public static VatAnnualPeriodDto From(VatSettlement settlement)
    {
        ArgumentNullException.ThrowIfNull(settlement);
        return new VatAnnualPeriodDto(
            settlement.Id,
            settlement.SettlementPeriod,
            settlement.PeriodType,
            settlement.Period,
            LedgerDateFormat.Day(settlement.PeriodFrom),
            LedgerDateFormat.Day(settlement.PeriodTo),
            settlement.Status,
            settlement.OutputVatAmount,
            settlement.InputVatAmount,
            settlement.NetVatPayable,
            settlement.NetVatCredit,
            settlement.PayableAmount);
    }
}
