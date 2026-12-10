// <copyright file="IEcommerceDriver.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Ecommerce.Common;

/// <summary>
/// One implementation per e-commerce platform. Every driver returns the same normalised structures, so the
/// synchronisation never depends on a platform.
/// </summary>
public interface IEcommerceDriver
{
    /// <summary>Tells whether the platform accepts the stored credentials. Never throws for an unreachable or refusing shop.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns><see langword="true"/> when the shop accepts the credentials.</returns>
    public Task<bool> TestConnectionAsync(CancellationToken cancellationToken);

    /// <summary>Gets the orders created since a moment.</summary>
    /// <param name="since">The moment, or null for every order.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The orders, oldest first.</returns>
    /// <exception cref="EcommerceException">The shop cannot be read.</exception>
    public Task<IReadOnlyList<RemoteOrder>> PullOrdersAsync(DateTime? since, CancellationToken cancellationToken);

    /// <summary>Sets the available quantity of a product or variant on the platform.</summary>
    /// <param name="target">The mapped record.</param>
    /// <param name="quantity">The quantity.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The outcome; not accepted when the record cannot be addressed.</returns>
    /// <exception cref="EcommerceException">The platform refuses the update.</exception>
    public Task<StockPushOutcome> PushStockAsync(StockTarget target, decimal quantity, CancellationToken cancellationToken);

    /// <summary>Creates products on the platform.</summary>
    /// <param name="products">The products.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>One result per product, with the ids of the shop.</returns>
    /// <exception cref="EcommerceException">The platform refuses a product.</exception>
    public Task<IReadOnlyList<PushProductResult>> PushProductsAsync(IReadOnlyList<PushProduct> products, CancellationToken cancellationToken);

    /// <summary>Translates a webhook delivery into the orders it carries.</summary>
    /// <param name="call">The delivery.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The orders; empty for deliveries that are not about orders.</returns>
    /// <exception cref="EcommerceException">The order cannot be read back from the shop.</exception>
    public Task<IReadOnlyList<RemoteOrder>> HandleWebhookAsync(EcommerceWebhookCall call, CancellationToken cancellationToken);

    /// <summary>Tells whether the delivery carries a valid signature for the secret of the channel.</summary>
    /// <param name="call">The delivery.</param>
    /// <returns><see langword="true"/> when the signature is valid.</returns>
    public bool VerifyWebhookSignature(EcommerceWebhookCall call);

    /// <summary>Gets the id the platform gave to the delivery, when it sends one. The signature does not cover it.</summary>
    /// <param name="call">The delivery.</param>
    /// <returns>The id, or null.</returns>
    public string? WebhookDeliveryId(EcommerceWebhookCall call);

    /// <summary>Gets the moment the platform triggered the delivery, when it says so. The signature does not cover it.</summary>
    /// <param name="call">The delivery.</param>
    /// <returns>The moment in UTC, or null.</returns>
    public DateTime? WebhookTriggeredAt(EcommerceWebhookCall call);
}
