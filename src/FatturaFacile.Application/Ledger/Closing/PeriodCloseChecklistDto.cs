// <copyright file="PeriodCloseChecklistDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Ledger.Closing;

/// <summary>
/// The close checklist of a fiscal period: the automatic checks read from the journals plus the tasks of the users.
/// </summary>
/// <param name="FiscalPeriodId">The fiscal period.</param>
/// <param name="PeriodName">The period name.</param>
/// <param name="Status">The period status.</param>
/// <param name="CanClose">Whether the period can be closed: no blocking check failed and no blocking task is open.</param>
/// <param name="Checks">The automatic checks.</param>
/// <param name="Tasks">The tasks of the users, oldest first.</param>
public sealed record PeriodCloseChecklistDto(
    Guid FiscalPeriodId,
    string PeriodName,
    string Status,
    bool CanClose,
    IReadOnlyList<PeriodCloseCheckDto> Checks,
    IReadOnlyList<PeriodCloseTaskDto> Tasks);
