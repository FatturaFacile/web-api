// <copyright file="ISmsSender.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Iam.Factors;

/// <summary>
/// Delivers a text message. The default implementation only logs that a message was discarded (never its content)
/// until a carrier transport is registered.
/// </summary>
public interface ISmsSender
{
    /// <summary>
    /// Sends a text message.
    /// </summary>
    /// <param name="phoneNumber">The destination in international format.</param>
    /// <param name="message">The message text.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task that completes when the message is handed to the carrier.</returns>
    public Task SendAsync(string phoneNumber, string message, CancellationToken cancellationToken);
}
