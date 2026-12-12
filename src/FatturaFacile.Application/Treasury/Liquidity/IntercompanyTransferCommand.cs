// <copyright file="IntercompanyTransferCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Treasury.Liquidity;

/// <summary>
/// Transfers funds between two bank accounts of the group.
/// </summary>
public sealed record IntercompanyTransferCommand : ICommand<IntercompanyFundingDto>, ITransactionalRequest
{
    /// <summary>Gets the bank account the money leaves.</summary>
    public Optional<Guid?> SourceBankAccountId { get; init; }

    /// <summary>Gets the bank account the money reaches.</summary>
    public Optional<Guid?> DestinationBankAccountId { get; init; }

    /// <summary>Gets the amount, positive with at most two decimals.</summary>
    public Optional<decimal?> Amount { get; init; }

    /// <summary>Gets the day of the transfer, today when left out.</summary>
    public Optional<DateOnly?> TransferDate { get; init; }

    /// <summary>Gets the intercompany interest rate, from 0 to 1 (0.025 when left out).</summary>
    public Optional<decimal?> IntercompanyInterestRate { get; init; }

    /// <summary>Gets the cash pool the transfer belongs to.</summary>
    public Optional<Guid?> CashPoolId { get; init; }
}
