// <copyright file="FxRevaluationDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.Accruals;
using FatturaFacile.Domain.Ledger;

namespace FatturaFacile.Application.Ledger.FxRevaluations;

/// <summary>
/// An exchange revaluation of open items as the API returns it (Laravel "OpenItemFxRevaluationController::present").
/// </summary>
/// <param name="Id">The identifier.</param>
/// <param name="RevaluationDate">The date of the revaluation.</param>
/// <param name="Side">The side: receivable or payable.</param>
/// <param name="Currency">The foreign currency.</param>
/// <param name="AccountId">The control account.</param>
/// <param name="ClosingRate">The closing rate with eight decimals.</param>
/// <param name="OpenAmount">The open amount in the foreign currency with four decimals.</param>
/// <param name="BookValue">The book value with four decimals.</param>
/// <param name="RevaluedValue">The value at the closing rate with four decimals.</param>
/// <param name="Difference">The difference with four decimals.</param>
/// <param name="OpenItems">The number of open items.</param>
/// <param name="JournalEntryId">The entry of the difference.</param>
/// <param name="ReversalDate">The date the entry is reversed on.</param>
/// <param name="ImparityDeferred">Whether the gain is held back by the imparity principle.</param>
/// <param name="TreatmentApplied">The treatment applied to the difference.</param>
public sealed record FxRevaluationDto(
    Guid Id,
    string RevaluationDate,
    string Side,
    string Currency,
    Guid AccountId,
    string ClosingRate,
    string OpenAmount,
    string BookValue,
    string RevaluedValue,
    string Difference,
    int OpenItems,
    Guid? JournalEntryId,
    string? ReversalDate,
    bool ImparityDeferred,
    string? TreatmentApplied)
{
    /// <summary>
    /// Builds the DTO of a revaluation.
    /// </summary>
    /// <param name="revaluation">The revaluation.</param>
    /// <returns>The DTO.</returns>
    public static FxRevaluationDto From(FxRevaluation revaluation)
    {
        ArgumentNullException.ThrowIfNull(revaluation);
        return new FxRevaluationDto(
            revaluation.Id,
            LedgerDateFormat.Day(revaluation.RevaluationDate),
            revaluation.Side,
            revaluation.Currency,
            revaluation.AccountId,
            AccrualAmounts.Text8(revaluation.ClosingRate),
            AccrualAmounts.Text4(revaluation.OpenAmount),
            AccrualAmounts.Text4(revaluation.BookValue),
            AccrualAmounts.Text4(revaluation.RevaluedValue),
            AccrualAmounts.Text4(revaluation.Difference),
            revaluation.OpenItems,
            revaluation.JournalEntryId,
            revaluation.ReversalDate is { } reversal ? LedgerDateFormat.Day(reversal) : null,
            revaluation.ImparityDeferred,
            revaluation.TreatmentApplied);
    }
}
