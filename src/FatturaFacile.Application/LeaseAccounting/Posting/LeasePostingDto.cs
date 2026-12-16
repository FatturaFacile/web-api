// <copyright file="LeasePostingDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.LeaseAccounting.Posting;

/// <summary>A period posted by a call.</summary>
/// <param name="Id">The posting.</param>
/// <param name="LeaseContractId">The lease.</param>
/// <param name="PeriodNumber">The month number.</param>
/// <param name="PostingDate">The posting date.</param>
/// <param name="JournalEntryId">The journal entry.</param>
/// <param name="Interest">The interest.</param>
/// <param name="Depreciation">The depreciation.</param>
/// <param name="Payment">The payment.</param>
public sealed record LeasePostingDto(
    Guid Id,
    Guid LeaseContractId,
    int PeriodNumber,
    DateOnly PostingDate,
    Guid JournalEntryId,
    string Interest,
    string Depreciation,
    string Payment);
