// <copyright file="EcommerceEntityTypes.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Ecommerce;

/// <summary>
/// The kinds of record a mapping links to a remote record.
/// </summary>
public static class EcommerceEntityTypes
{
    /// <summary>A product.</summary>
    public const string Product = "product";

    /// <summary>A variant of a product.</summary>
    public const string ProductVariant = "product_variant";

    /// <summary>An order.</summary>
    public const string Order = "order";

    /// <summary>A customer.</summary>
    public const string Contact = "contact";
}
