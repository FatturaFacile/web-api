// <copyright file="ICommunicationTransport.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Communication;

/// <summary>Delivers a message through a driver. Provider failures are results, not exceptions; nothing is retried.</summary>
public interface ICommunicationTransport
{
    /// <summary>Sends a message.</summary>
    /// <param name="message">The message.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The outcome.</returns>
    public Task<TransportResult> SendAsync(TransportMessage message, CancellationToken cancellationToken);
}
