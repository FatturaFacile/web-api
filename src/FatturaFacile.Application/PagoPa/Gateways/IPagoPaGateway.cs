// <copyright file="IPagoPaGateway.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.PagoPa.Gateways;

/// <summary>The services of the PagoPA intermediary: the debt positions (GPD) and the messages on the App IO.</summary>
public interface IPagoPaGateway
{
    /// <summary>Checks that the services answer and accept the credentials.</summary>
    /// <param name="target">The services of the configuration.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The outcome; a failure is reported, not thrown.</returns>
    public Task<PagoPaConnectionResult> TestConnectionAsync(PagoPaGatewayTarget target, CancellationToken cancellationToken);

    /// <summary>Creates a debt position at GPD and publishes it.</summary>
    /// <param name="target">The services of the configuration.</param>
    /// <param name="request">The debt position.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The receipt.</returns>
    /// <exception cref="PagoPaGatewayException">GPD refused it or cannot be reached.</exception>
    public Task<PagoPaPublishReceipt> PublishAsync(PagoPaGatewayTarget target, PagoPaPublishRequest request, CancellationToken cancellationToken);

    /// <summary>Tells a debtor about a payment notice with a message on the App IO.</summary>
    /// <param name="target">The services of the configuration.</param>
    /// <param name="message">The message.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The receipt.</returns>
    /// <exception cref="PagoPaGatewayException">The App IO refused it or cannot be reached.</exception>
    public Task<PagoPaAppIoReceipt> NotifyAppIoAsync(PagoPaGatewayTarget target, PagoPaAppIoMessage message, CancellationToken cancellationToken);
}
