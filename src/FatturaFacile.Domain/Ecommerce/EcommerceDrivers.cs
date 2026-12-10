// <copyright file="EcommerceDrivers.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Ecommerce;

/// <summary>
/// The e-commerce platforms a channel can connect to.
/// </summary>
public static class EcommerceDrivers
{
    /// <summary>WooCommerce / WordPress REST API.</summary>
    public const string WooCommerce = "woocommerce";

    /// <summary>Shopify Admin REST API.</summary>
    public const string Shopify = "shopify";

    /// <summary>PrestaShop Webservice.</summary>
    public const string PrestaShop = "prestashop";

    /// <summary>Gets every supported driver.</summary>
    public static IReadOnlyList<string> All { get; } = [WooCommerce, Shopify, PrestaShop];
}
