// <copyright file="IEbillGateway.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.SwissEbill.Gateways;

/// <summary>
/// The port to a Swiss eBill network access point (SIX Paynet, PostFinance eBill) or to the sandbox simulator. The
/// submission, recall and status calls are added with the transmissions (slice B6d).
/// </summary>
public interface IEbillGateway
{
    /// <summary>
    /// Verifies the credentials and the reachability of the gateway. A gateway failure is a result, never an exception.
    /// </summary>
    /// <param name="target">The issuer connection.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The outcome.</returns>
    public Task<EbillConnectionResult> TestConnectionAsync(EbillGatewayTarget target, CancellationToken cancellationToken);

    /// <summary>
    /// Asks the participant directory for one identifier.
    /// </summary>
    /// <param name="target">The issuer connection.</param>
    /// <param name="criteria">The identifier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The participant, or <see langword="null"/> when none matches.</returns>
    /// <exception cref="EbillGatewayException">The directory cannot be asked.</exception>
    public Task<ParticipantRecord?> LookupParticipantAsync(EbillGatewayTarget target, ParticipantLookupCriteria criteria, CancellationToken cancellationToken);
}
