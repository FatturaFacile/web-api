// <copyright file="IndexationLogDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.RecurringContracts.Contracts;

/// <summary>
/// An applied indexation as the API returns it.
/// </summary>
/// <param name="Id">The log row.</param>
/// <param name="RecurringContractId">The contract.</param>
/// <param name="ClauseId">The clause.</param>
/// <param name="PeriodFrom">The old index month.</param>
/// <param name="PeriodTo">The new index month.</param>
/// <param name="OldIndexValue">The old index value.</param>
/// <param name="NewIndexValue">The new index value.</param>
/// <param name="RawDeltaPercent">The index change in percent.</param>
/// <param name="AppliedDeltaPercent">The applied change in percent.</param>
/// <param name="OldRecurringTotal">The recurring total before.</param>
/// <param name="NewRecurringTotal">The recurring total after.</param>
/// <param name="AppliedAt">When it was applied.</param>
/// <param name="AppliedByUserId">The user who applied it.</param>
public sealed record IndexationLogDto(
    Guid Id,
    Guid RecurringContractId,
    Guid ClauseId,
    string PeriodFrom,
    string PeriodTo,
    string OldIndexValue,
    string NewIndexValue,
    string RawDeltaPercent,
    string AppliedDeltaPercent,
    string OldRecurringTotal,
    string NewRecurringTotal,
    DateTime AppliedAt,
    Guid? AppliedByUserId);
