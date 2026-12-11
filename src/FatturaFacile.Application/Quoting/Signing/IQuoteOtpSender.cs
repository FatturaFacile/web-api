// <copyright file="IQuoteOtpSender.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Quoting.Signing;

/// <summary>
/// Delivers the one-time code of a signature to the customer (Laravel "QuoteOtpRequested" notification).
/// </summary>
public interface IQuoteOtpSender
{
    /// <summary>
    /// Sends the code.
    /// </summary>
    /// <param name="channel">The channel: "email" or "sms".</param>
    /// <param name="destination">The email address or the phone number.</param>
    /// <param name="code">The code.</param>
    /// <param name="quoteNumber">The quote the code signs.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task that completes when the code is handed over.</returns>
    public Task SendAsync(string channel, string destination, string code, string quoteNumber, CancellationToken cancellationToken);
}
