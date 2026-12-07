// <copyright file="TaxSettlementF24Dto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Taxation;
using FatturaFacile.Domain.Ledger;

namespace FatturaFacile.Application.Ledger.TaxSettlements;

/// <summary>
/// The data of the F24 payment of a VAT settlement (Laravel "TaxSettlementExportService::f24"): the tax code of the payment, the
/// reference period, the due date and the amounts.
/// </summary>
/// <param name="SettlementId">The settlement.</param>
/// <param name="TaxCode">The F24 tax code (codice tributo).</param>
/// <param name="PeriodType">The periodicity.</param>
/// <param name="Year">The year.</param>
/// <param name="Period">The number of the month, quarter or half.</param>
/// <param name="ReferencePeriod">The label of the period.</param>
/// <param name="DueDate">The day the payment is due.</param>
/// <param name="Amount">The amount to pay, interest included.</param>
/// <param name="InterestAmount">The interest in the amount.</param>
/// <param name="Currency">The currency.</param>
public sealed record TaxSettlementF24Dto(
    Guid SettlementId,
    string TaxCode,
    string PeriodType,
    int Year,
    int Period,
    string ReferencePeriod,
    string DueDate,
    string Amount,
    string InterestAmount,
    string Currency)
{
    private const int DueDay = 16;

    /// <summary>
    /// Builds the F24 data of a settlement. The due date is the 16th of the month after the period; the last quarter, which is
    /// paid with the annual balance, is due on 16 March.
    /// </summary>
    /// <param name="settlement">The settlement.</param>
    /// <returns>The F24 data.</returns>
    public static TaxSettlementF24Dto From(VatSettlement settlement)
    {
        ArgumentNullException.ThrowIfNull(settlement);
        var due = string.Equals(settlement.PeriodType, VatPeriodicities.Quarterly, StringComparison.Ordinal) && settlement.Period == 4
            ? new DateOnly(settlement.PeriodTo.Year + 1, 3, DueDay)
            : new DateOnly(settlement.PeriodTo.AddMonths(1).Year, settlement.PeriodTo.AddMonths(1).Month, DueDay);
        return new TaxSettlementF24Dto(
            settlement.Id,
            ItalianVatPeriod.F24TaxCode(settlement.PeriodFrom.ToDateTime(TimeOnly.MinValue), settlement.PeriodTo.ToDateTime(TimeOnly.MinValue)),
            settlement.PeriodType,
            settlement.Year,
            settlement.Period,
            settlement.SettlementPeriod,
            LedgerDateFormat.Day(due),
            VatSettlementDto.Two(settlement.PayableAmount),
            VatSettlementDto.Two(settlement.InterestAmount),
            settlement.Currency);
    }
}
