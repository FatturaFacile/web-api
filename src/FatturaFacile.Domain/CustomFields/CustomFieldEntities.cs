// <copyright file="CustomFieldEntities.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.CustomFields;

/// <summary>The entities that carry custom fields and that an entity reference field can point to.</summary>
public static class CustomFieldEntities
{
    /// <summary>Customers (contacts).</summary>
    public const string Customer = "customer";

    /// <summary>Products.</summary>
    public const string Product = "product";

    /// <summary>Quotes.</summary>
    public const string Quote = "quote";

    /// <summary>Invoices.</summary>
    public const string Invoice = "invoice";

    /// <summary>Delivery notes.</summary>
    public const string DeliveryNote = "delivery_note";

    /// <summary>Gets every entity.</summary>
    public static IReadOnlyList<string> All { get; } = [Customer, Product, Quote, Invoice, DeliveryNote];

    /// <summary>Tells whether the value names an entity.</summary>
    /// <param name="entity">The value.</param>
    /// <returns><see langword="true"/> when it is an entity.</returns>
    public static bool IsKnown(string? entity) => entity is not null && All.Contains(entity, StringComparer.Ordinal);

    /// <summary>Gets the columns of the entity that formulas and rules can read next to the custom fields.</summary>
    /// <param name="entity">The entity.</param>
    /// <returns>The columns; empty for an unknown entity.</returns>
    public static IReadOnlyList<string> StandardFields(string entity) => entity switch
    {
        Customer => ["type", "legal_type", "country", "company_name", "first_name", "last_name", "email", "payment_terms_days", "document_language"],
        Product => ["sku", "name", "unit_measure", "cost_price", "sale_price", "tax_rate"],
        Quote => ["quote_number", "date", "valid_until", "currency", "total_net", "total_tax", "total_gross", "status"],
        Invoice => ["invoice_number", "invoice_type", "date", "due_date", "currency", "total_net", "total_tax", "total_gross", "payment_status"],
        DeliveryNote => ["ddt_number", "date", "currency", "packages_count", "gross_weight_kg"],
        _ => [],
    };
}
