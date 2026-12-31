// <copyright file="IOmniMessageSender.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.OmnichannelMessaging;

/// <summary>Hands a message to the provider of an account. Provider failures are results, not exceptions; nothing is retried.</summary>
public interface IOmniMessageSender
{
    /// <summary>Sends a free-form text.</summary>
    /// <param name="message">The message.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The outcome.</returns>
    public Task<OmniSendResult> SendAsync(OmniSendRequest message, CancellationToken cancellationToken);
}
