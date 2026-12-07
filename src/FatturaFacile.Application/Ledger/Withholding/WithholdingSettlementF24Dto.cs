// <copyright file="WithholdingSettlementF24Dto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.TaxSettlements;
using FatturaFacile.Domain.Ledger;

namespace FatturaFacile.Application.Ledger.Withholding;

/// <summary>
/// The data of the F24 payment of a withholding settlement (Laravel "WithholdingSettlementService::f24"): one row per F24 tax code
/// with the reference period and the amount.
/// </summary>
/// <param name="SettlementId">The settlement.</param>
/// <param name="Year">The year.</param>
/// <param name="Month">The month.</param>
/// <param name="ReferencePeriod">The label of the period, such as "2026-03".</param>
/// <param name="DueDate">The day the payment is due.</param>
/// <param name="Currency">The currency.</param>
/// <param name="TotalAmount">The total to pay with the F24 form.</param>
/// <param name="Rows">The rows of the form.</param>
public sealed record WithholdingSettlementF24Dto(
    Guid SettlementId,
    int Year,
    int Month,
    string ReferencePeriod,
    string DueDate,
    string Currency,
    string TotalAmount,
    IReadOnlyList<WithholdingSettlementF24RowDto> Rows)
{
    /// <summary>
    /// Builds the F24 data of a settlement: the lines that carry an F24 tax code, added up by code.
    /// </summary>
    /// <param name="settlement">The settlement.</param>
    /// <param name="lines">The lines of the settlement.</param>
    /// <returns>The F24 data.</returns>
    public static WithholdingSettlementF24Dto From(WithholdingSettlement settlement, IReadOnlyList<WithholdingSettlementLine> lines)
    {
        ArgumentNullException.ThrowIfNull(settlement);
        ArgumentNullException.ThrowIfNull(lines);
        var period = settlement.PeriodLabel;
        var rows = lines
            .Where(l => l.F24Code is not null)
            .GroupBy(l => l.F24Code!, StringComparer.Ordinal)
            .OrderBy(g => g.Key, StringComparer.Ordinal)
            .Select(g => new WithholdingSettlementF24RowDto(g.Key, period, VatSettlementDto.Two(g.Sum(l => l.WithheldAmount))))
            .ToList();
        return new WithholdingSettlementF24Dto(
            settlement.Id,
            settlement.Year,
            settlement.Month,
            period,
            LedgerDateFormat.Day(settlement.DueDate),
            settlement.Currency,
            VatSettlementDto.Two(settlement.TotalF24),
            rows);
    }
}
