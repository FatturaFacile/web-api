// <copyright file="IntercompanyFundingPresenter.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Treasury;

namespace FatturaFacile.Application.Treasury.Liquidity;

/// <summary>
/// Turns an intercompany transfer into what the API shows.
/// </summary>
public static class IntercompanyFundingPresenter
{
    /// <summary>
    /// Presents a transfer.
    /// </summary>
    /// <param name="funding">The transfer.</param>
    /// <returns>The transfer as the API shows it.</returns>
    public static IntercompanyFundingDto Present(IntercompanyFunding funding)
    {
        ArgumentNullException.ThrowIfNull(funding);
        return new IntercompanyFundingDto(
            funding.Id,
            funding.CashPoolId,
            funding.SourceBankAccountId,
            funding.DestinationBankAccountId,
            funding.TransferAmount,
            funding.TransferDate,
            funding.IntercompanyInterestRate,
            funding.GlJournalEntryId,
            funding.Status,
            funding.CreatedAt,
            funding.UpdatedAt);
    }
}
