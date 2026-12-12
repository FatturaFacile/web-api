// <copyright file="RefusingOpenBankingGateway.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Treasury.OpenBanking;

namespace FatturaFacile.Infrastructure.Treasury;

/// <summary>The provider of an installation that configured none: every call is refused.</summary>
public sealed class RefusingOpenBankingGateway : IOpenBankingGateway
{
    /// <inheritdoc/>
    public string Name => "refused";

    /// <inheritdoc/>
    public bool IsAvailable => false;

    /// <inheritdoc/>
    public Task<OpenBankingGrant> RequestConsentAsync(string iban, CancellationToken cancellationToken) => throw OpenBankingErrors.ProviderRequired();

    /// <inheritdoc/>
    public Task<OpenBankingBalanceDto> AccountBalanceAsync(string accessToken, string iban, CancellationToken cancellationToken) => throw OpenBankingErrors.ProviderRequired();

    /// <inheritdoc/>
    public Task<IReadOnlyList<OpenBankingTransactionDto>> TransactionsAsync(string accessToken, string iban, DateOnly from, DateOnly to, CancellationToken cancellationToken) =>
        throw OpenBankingErrors.ProviderRequired();

    /// <inheritdoc/>
    public Task<OpenBankingReceipt> InitiatePaymentAsync(string accessToken, OpenBankingPaymentOrder order, CancellationToken cancellationToken) =>
        throw OpenBankingErrors.ProviderRequired();

    /// <inheritdoc/>
    public Task<string> PaymentStatusAsync(string accessToken, string externalPaymentId, CancellationToken cancellationToken) => throw OpenBankingErrors.ProviderRequired();
}
