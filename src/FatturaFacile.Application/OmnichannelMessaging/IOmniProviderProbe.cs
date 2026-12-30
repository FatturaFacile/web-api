// <copyright file="IOmniProviderProbe.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.OmnichannelMessaging;

/// <summary>Checks the credentials of an account at its provider.</summary>
public interface IOmniProviderProbe
{
    /// <summary>Checks the credentials.</summary>
    /// <param name="account">The account.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The outcome; provider failures are results, not exceptions.</returns>
    public Task<OmniProbeResult> TestAsync(OmniProbeAccount account, CancellationToken cancellationToken);

    /// <summary>Points a Telegram bot at the callback address of its account.</summary>
    /// <param name="account">The account.</param>
    /// <param name="callbackUrl">The callback address.</param>
    /// <param name="secretToken">The secret Telegram sends back with every callback.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The outcome.</returns>
    public Task<OmniProbeResult> RegisterTelegramWebhookAsync(OmniProbeAccount account, Uri callbackUrl, string? secretToken, CancellationToken cancellationToken);
}
