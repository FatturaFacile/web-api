// <copyright file="WithholdingSettlementDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json.Serialization;
using FatturaFacile.Application.Ledger.TaxSettlements;
using FatturaFacile.Domain.Ledger;

namespace FatturaFacile.Application.Ledger.Withholding;

/// <summary>
/// A withholding settlement as the API returns it (Laravel "WithholdingSettlementResource"): the totals are fixed-decimal texts and the
/// lines are present only when they were loaded.
/// </summary>
/// <param name="Id">The identifier.</param>
/// <param name="Year">The year.</param>
/// <param name="Month">The month.</param>
/// <param name="Currency">The currency.</param>
/// <param name="TotalWithheld">The total tax withheld.</param>
/// <param name="TotalF24">The part paid with the F24 form.</param>
/// <param name="DueDate">The day the F24 payment is due.</param>
/// <param name="Status">The status.</param>
/// <param name="PaymentDate">The day of the payment.</param>
/// <param name="PaymentJournalId">The payment entry of the ledger.</param>
/// <param name="Lines">The lines, when loaded.</param>
public sealed record WithholdingSettlementDto(
    Guid Id,
    int Year,
    int Month,
    string Currency,
    string TotalWithheld,
    string TotalF24,
    string DueDate,
    string Status,
    string? PaymentDate,
    Guid? PaymentJournalId,
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] IReadOnlyList<WithholdingSettlementLineDto>? Lines)
{
    /// <summary>
    /// Builds the DTO of a settlement.
    /// </summary>
    /// <param name="settlement">The settlement.</param>
    /// <param name="lines">The lines, or <see langword="null"/> when they were not loaded.</param>
    /// <returns>The DTO.</returns>
    public static WithholdingSettlementDto From(WithholdingSettlement settlement, IReadOnlyList<WithholdingSettlementLine>? lines)
    {
        ArgumentNullException.ThrowIfNull(settlement);
        return new WithholdingSettlementDto(
            settlement.Id,
            settlement.Year,
            settlement.Month,
            settlement.Currency,
            VatSettlementDto.Two(settlement.TotalWithheld),
            VatSettlementDto.Two(settlement.TotalF24),
            LedgerDateFormat.Day(settlement.DueDate),
            settlement.Status,
            settlement.PaymentDate is { } day ? LedgerDateFormat.Day(day) : null,
            settlement.PaymentJournalId,
            lines?.Select(WithholdingSettlementLineDto.From).ToList());
    }
}
