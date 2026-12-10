// <copyright file="EcommerceDriverFactory.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ecommerce.Common;
using FatturaFacile.Domain.Ecommerce;

namespace FatturaFacile.Infrastructure.Ecommerce;

/// <summary>
/// Creates the driver of a channel from its platform, on the guarded named HTTP client.
/// </summary>
/// <param name="httpClients">The HTTP client factory.</param>
/// <param name="clock">The clock.</param>
public sealed class EcommerceDriverFactory(IHttpClientFactory httpClients, TimeProvider clock) : IEcommerceDriverFactory
{
    /// <summary>The name of the guarded HTTP client.</summary>
    public const string HttpClientName = "ecommerce";

    /// <inheritdoc/>
    public IEcommerceDriver Create(EcommerceChannelContext context)
    {
        ArgumentNullException.ThrowIfNull(context);
#pragma warning disable IDISP001 // The client of IHttpClientFactory is owned by the factory handler pool and is handed to the driver.
        var client = httpClients.CreateClient(HttpClientName);
#pragma warning restore IDISP001
        return context.Driver switch
        {
            EcommerceDrivers.WooCommerce => new WooCommerceDriver(client, context, clock),
            EcommerceDrivers.Shopify => new ShopifyDriver(client, context, clock),
            EcommerceDrivers.PrestaShop => new PrestaShopDriver(client, context, clock),
            _ => throw EcommerceException.Because(EcommerceException.UnsupportedDriver, "driver", context.Driver),
        };
    }
}
