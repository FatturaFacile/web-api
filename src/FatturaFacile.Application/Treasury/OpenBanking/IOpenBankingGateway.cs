// <copyright file="IOpenBankingGateway.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Treasury.OpenBanking;

/// <summary>
/// The port to an open banking (PSD2) provider (Laravel "OpenBankingGateway"). A provider that cannot be used throws
/// <see cref="Exceptions.ServiceUnavailableException"/>.
/// </summary>
public interface IOpenBankingGateway
{
    /// <summary>Gets the name of the driver.</summary>
    public string Name { get; }

    /// <summary>Gets a value indicating whether the provider can be used.</summary>
    public bool IsAvailable { get; }

    /// <summary>Asks for access to an account.</summary>
    /// <param name="iban">The IBAN, without spaces.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The consent the provider gives.</returns>
    public Task<OpenBankingGrant> RequestConsentAsync(string iban, CancellationToken cancellationToken);

    /// <summary>Reads the balance of an account.</summary>
    /// <param name="accessToken">The access token.</param>
    /// <param name="iban">The IBAN.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The balance.</returns>
    public Task<OpenBankingBalanceDto> AccountBalanceAsync(string accessToken, string iban, CancellationToken cancellationToken);

    /// <summary>Reads the booked movements of an account.</summary>
    /// <param name="accessToken">The access token.</param>
    /// <param name="iban">The IBAN.</param>
    /// <param name="from">The first day.</param>
    /// <param name="to">The last day.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The movements.</returns>
    public Task<IReadOnlyList<OpenBankingTransactionDto>> TransactionsAsync(string accessToken, string iban, DateOnly from, DateOnly to, CancellationToken cancellationToken);

    /// <summary>Initiates a payment.</summary>
    /// <param name="accessToken">The access token.</param>
    /// <param name="order">The payment.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The identifier and status of the payment at the provider.</returns>
    public Task<OpenBankingReceipt> InitiatePaymentAsync(string accessToken, OpenBankingPaymentOrder order, CancellationToken cancellationToken);

    /// <summary>Reads the status of a payment.</summary>
    /// <param name="accessToken">The access token.</param>
    /// <param name="externalPaymentId">The identifier at the provider.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The status.</returns>
    public Task<string> PaymentStatusAsync(string accessToken, string externalPaymentId, CancellationToken cancellationToken);
}
