// <copyright file="CloseChecklistDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Ledger.Periods;

/// <summary>
/// The close checklist of a period.
/// </summary>
/// <param name="PeriodId">The period.</param>
/// <param name="PeriodName">The name of the period.</param>
/// <param name="Status">The status of the period.</param>
/// <param name="CanClose">Whether no blocking check fails.</param>
/// <param name="Items">The checks.</param>
public sealed record CloseChecklistDto(Guid PeriodId, string PeriodName, string Status, bool CanClose, IReadOnlyList<CloseChecklistItemDto> Items);
