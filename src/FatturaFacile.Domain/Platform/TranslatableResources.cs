// <copyright file="TranslatableResources.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Platform;

/// <summary>The master data whose text fields can be translated.</summary>
public static class TranslatableResources
{
    /// <summary>Products.</summary>
    public const string Products = "products";

    /// <summary>Product categories.</summary>
    public const string ProductCategories = "product-categories";

    /// <summary>Payment terms.</summary>
    public const string PaymentTerms = "payment-terms";

    /// <summary>Units of measure.</summary>
    public const string UnitsOfMeasure = "units-of-measure";

    /// <summary>Gets the translatable fields of a resource; none for an unknown resource.</summary>
    /// <param name="resource">The resource.</param>
    /// <returns>The fields.</returns>
    public static IReadOnlyList<string> FieldsOf(string resource) => resource switch
    {
        Products or ProductCategories => ["name", "description"],
        PaymentTerms => ["name", "invoice_clause"],
        UnitsOfMeasure => ["name", "symbol"],
        _ => [],
    };
}
