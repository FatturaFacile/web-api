// <copyright file="BankFxRevaluationDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Treasury.FxRisk;

/// <summary>The unrealised exchange difference of a bank account.</summary>
/// <param name="Id">The revaluation.</param>
/// <param name="BankAccountId">The bank account.</param>
/// <param name="PeriodEndDate">The period end.</param>
/// <param name="Currency">The currency.</param>
/// <param name="ClosingRate">Units of the currency per unit of the accounting currency.</param>
/// <param name="ForeignAmount">The balance in the currency.</param>
/// <param name="BookValueBase">The book value.</param>
/// <param name="RevaluedMarketBase">The value at the closing rate.</param>
/// <param name="UnrealizedGainLoss">The difference.</param>
/// <param name="GlJournalEntryId">The journal entry.</param>
public sealed record BankFxRevaluationDto(
    Guid Id,
    Guid BankAccountId,
    DateOnly PeriodEndDate,
    string Currency,
    decimal ClosingRate,
    decimal ForeignAmount,
    decimal BookValueBase,
    decimal RevaluedMarketBase,
    decimal UnrealizedGainLoss,
    Guid? GlJournalEntryId);
