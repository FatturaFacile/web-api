// <copyright file="VatPeriodSettlementDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using System.Text.Json.Serialization;
using FatturaFacile.Application.Ledger.TaxSettlements;
using FatturaFacile.Domain.Ledger;

namespace FatturaFacile.Application.Ledger.VatPeriods;

/// <summary>
/// A VAT period settlement as the API returns it (Laravel "VatPeriodSettlementController::present"): the listing leaves out the
/// calculation, the detail has it.
/// </summary>
/// <param name="Id">The identifier.</param>
/// <param name="VatSettlementId">The VAT settlement of the same period.</param>
/// <param name="Jurisdiction">The jurisdiction.</param>
/// <param name="PeriodType">The periodicity.</param>
/// <param name="PeriodFrom">The first day.</param>
/// <param name="PeriodTo">The last day.</param>
/// <param name="Regime">The regime.</param>
/// <param name="Basis">The VAT basis.</param>
/// <param name="PayableAmount">The amount to pay.</param>
/// <param name="Status">The status.</param>
/// <param name="LockedAt">The moment of the lock.</param>
/// <param name="LockedBy">The user who locked the period.</param>
/// <param name="FiledAt">The moment of the filing.</param>
/// <param name="Calculation">The snapshot of the calculation, in the detail only.</param>
public sealed record VatPeriodSettlementDto(
    Guid Id,
    Guid? VatSettlementId,
    string Jurisdiction,
    string PeriodType,
    string PeriodFrom,
    string PeriodTo,
    string? Regime,
    string? Basis,
    string PayableAmount,
    string Status,
    string? LockedAt,
    Guid? LockedBy,
    string? FiledAt,
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] JsonElement? Calculation)
{
    /// <summary>
    /// Builds the DTO of a period settlement.
    /// </summary>
    /// <param name="period">The period settlement.</param>
    /// <param name="withCalculation">Whether the snapshot of the calculation is included.</param>
    /// <returns>The DTO.</returns>
    public static VatPeriodSettlementDto From(VatSettlementPeriod period, bool withCalculation)
    {
        ArgumentNullException.ThrowIfNull(period);
        return new VatPeriodSettlementDto(
            period.Id,
            period.VatSettlementId,
            period.Jurisdiction,
            period.PeriodType,
            LedgerDateFormat.Day(period.PeriodFrom),
            LedgerDateFormat.Day(period.PeriodTo),
            period.Regime,
            period.Basis,
            VatSettlementDto.Two(period.PayableAmount),
            period.Status,
            LedgerDateFormat.Instant(period.LockedAt),
            period.LockedBy,
            LedgerDateFormat.Instant(period.FiledAt),
            withCalculation ? Snapshot(period.CalculationJson) : null);
    }

    private static JsonElement Snapshot(string json)
    {
        using var document = JsonDocument.Parse(json);
        return document.RootElement.Clone();
    }
}
