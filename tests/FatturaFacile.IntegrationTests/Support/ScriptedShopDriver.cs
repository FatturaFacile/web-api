// <copyright file="ScriptedShopDriver.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ecommerce.Common;

namespace FatturaFacile.IntegrationTests.Support;

/// <summary>
/// A shop driver that answers what the <see cref="ScriptedShop"/> says.
/// </summary>
/// <param name="shop">The pretend shop.</param>
public sealed class ScriptedShopDriver(ScriptedShop shop) : IEcommerceDriver
{
    /// <inheritdoc/>
    public Task<bool> TestConnectionAsync(CancellationToken cancellationToken) => Task.FromResult(shop.Connected);

    /// <inheritdoc/>
    public Task<IReadOnlyList<RemoteOrder>> PullOrdersAsync(DateTime? since, CancellationToken cancellationToken) =>
        shop.Failing
            ? throw EcommerceException.Because(EcommerceException.ConnectionFailed, "operation", "orders")
            : Task.FromResult<IReadOnlyList<RemoteOrder>>([.. shop.Orders]);

    /// <inheritdoc/>
    public Task<StockPushOutcome> PushStockAsync(StockTarget target, decimal quantity, CancellationToken cancellationToken) =>
        Task.FromResult(StockPushOutcome.Skipped);

    /// <inheritdoc/>
    public Task<IReadOnlyList<PushProductResult>> PushProductsAsync(IReadOnlyList<PushProduct> products, CancellationToken cancellationToken) =>
        Task.FromResult<IReadOnlyList<PushProductResult>>([]);

    /// <inheritdoc/>
    public Task<IReadOnlyList<RemoteOrder>> HandleWebhookAsync(EcommerceWebhookCall call, CancellationToken cancellationToken) =>
        shop.Failing
            ? throw EcommerceException.Because(EcommerceException.ConnectionFailed, "operation", "order")
            : Task.FromResult<IReadOnlyList<RemoteOrder>>([.. shop.Orders]);

    /// <inheritdoc/>
    public bool VerifyWebhookSignature(EcommerceWebhookCall call)
    {
        ArgumentNullException.ThrowIfNull(call);
        return string.Equals(call.Header("X-Test-Signature"), ScriptedShop.ValidSignature, StringComparison.Ordinal);
    }

    /// <inheritdoc/>
    public string? WebhookDeliveryId(EcommerceWebhookCall call)
    {
        ArgumentNullException.ThrowIfNull(call);
        return call.Header("X-Test-Delivery");
    }

    /// <inheritdoc/>
    public DateTime? WebhookTriggeredAt(EcommerceWebhookCall call) => null;
}
