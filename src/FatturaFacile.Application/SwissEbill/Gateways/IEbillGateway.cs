// <copyright file="IEbillGateway.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.SwissEbill.Gateways;

/// <summary>
/// The access point of the eBill network (SIX Paynet, PostFinance or the simulator).
/// </summary>
public interface IEbillGateway
{
    /// <summary>
    /// Checks that the gateway answers and accepts the credentials.
    /// </summary>
    /// <param name="target">The gateway of the issuer.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The outcome; a failure is reported, not thrown.</returns>
    public Task<EbillConnectionResult> TestConnectionAsync(EbillGatewayTarget target, CancellationToken cancellationToken);

    /// <summary>
    /// Looks a participant up.
    /// </summary>
    /// <param name="target">The gateway of the issuer.</param>
    /// <param name="criteria">What to look for.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The participant, or <see langword="null"/> when unknown.</returns>
    /// <exception cref="EbillGatewayException">The directory cannot be asked.</exception>
    public Task<ParticipantRecord?> LookupParticipantAsync(EbillGatewayTarget target, ParticipantLookupCriteria criteria, CancellationToken cancellationToken);

    /// <summary>
    /// Hands an invoice to the network.
    /// </summary>
    /// <param name="target">The gateway of the issuer.</param>
    /// <param name="submission">The invoice.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The receipt.</returns>
    /// <exception cref="EbillGatewayException">The gateway refused it or cannot be reached.</exception>
    public Task<EbillReceipt> SubmitAsync(EbillGatewayTarget target, EbillSubmission submission, CancellationToken cancellationToken);

    /// <summary>
    /// Recalls an invoice the debtor has not decided on.
    /// </summary>
    /// <param name="target">The gateway of the issuer.</param>
    /// <param name="transactionId">The transaction.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task that completes when the gateway accepted the recall.</returns>
    /// <exception cref="EbillGatewayException">The gateway refused it or cannot be reached.</exception>
    public Task RecallAsync(EbillGatewayTarget target, string transactionId, CancellationToken cancellationToken);

    /// <summary>
    /// Asks what happened to a transaction.
    /// </summary>
    /// <param name="target">The gateway of the issuer.</param>
    /// <param name="transactionId">The transaction.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The notifications, oldest first; unknown types are skipped.</returns>
    /// <exception cref="EbillGatewayException">The gateway refused it or cannot be reached.</exception>
    public Task<IReadOnlyList<EbillNotification>> FetchStatusAsync(EbillGatewayTarget target, string transactionId, CancellationToken cancellationToken);
}
