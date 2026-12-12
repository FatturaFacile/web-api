// <copyright file="IntercompanyFundingDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Treasury.Liquidity;

/// <summary>
/// An intercompany transfer as the API shows it (Laravel "IntercompanyFunding").
/// </summary>
/// <param name="Id">The transfer.</param>
/// <param name="CashPoolId">The cash pool the transfer sweeps, if any.</param>
/// <param name="SourceBankAccountId">The bank account the money leaves.</param>
/// <param name="DestinationBankAccountId">The bank account the money reaches.</param>
/// <param name="TransferAmount">The amount.</param>
/// <param name="TransferDate">The day of the transfer.</param>
/// <param name="IntercompanyInterestRate">The intercompany interest rate, as a fraction.</param>
/// <param name="GlJournalEntryId">The journal entry of the transfer, if one was booked.</param>
/// <param name="Status">The status.</param>
/// <param name="CreatedAt">When the transfer was recorded.</param>
/// <param name="UpdatedAt">When the transfer was last changed.</param>
public sealed record IntercompanyFundingDto(
    Guid Id,
    Guid? CashPoolId,
    Guid SourceBankAccountId,
    Guid DestinationBankAccountId,
    decimal TransferAmount,
    DateOnly TransferDate,
    decimal IntercompanyInterestRate,
    Guid? GlJournalEntryId,
    string Status,
    DateTime? CreatedAt,
    DateTime? UpdatedAt);
