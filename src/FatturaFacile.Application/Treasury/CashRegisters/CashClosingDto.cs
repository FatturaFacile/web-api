// <copyright file="CashClosingDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Treasury.CashRegisters;

/// <summary>
/// The closing of a day of a cash register as the API shows it (Laravel "CashClosingResource").
/// </summary>
/// <param name="Id">The closing.</param>
/// <param name="CashRegisterId">The cash register.</param>
/// <param name="ClosingDate">The closed day.</param>
/// <param name="OpeningBalance">The cash at the start of the day.</param>
/// <param name="TotalIn">The receipts of the day.</param>
/// <param name="TotalOut">The payments of the day.</param>
/// <param name="ExpectedBalance">The cash the books say is in the till.</param>
/// <param name="CountedBalance">The cash counted in the till.</param>
/// <param name="Difference">The counted cash less the expected cash.</param>
/// <param name="DifferenceJournalEntryId">The journal entry that booked the difference.</param>
/// <param name="Notes">The notes.</param>
public sealed record CashClosingDto(
    Guid Id,
    Guid CashRegisterId,
    DateOnly ClosingDate,
    decimal OpeningBalance,
    decimal TotalIn,
    decimal TotalOut,
    decimal ExpectedBalance,
    decimal CountedBalance,
    decimal Difference,
    Guid? DifferenceJournalEntryId,
    string? Notes);
