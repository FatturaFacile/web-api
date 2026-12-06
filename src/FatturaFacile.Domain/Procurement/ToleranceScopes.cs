// <copyright file="ToleranceScopes.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Procurement;

/// <summary>
/// The scopes of a matching tolerance rule (Laravel "ToleranceScope"): the narrower scope wins.
/// </summary>
public static class ToleranceScopes
{
    /// <summary>
    /// Every invoice of the tenant.
    /// </summary>
    public const string Tenant = "tenant";

    /// <summary>
    /// An item category.
    /// </summary>
    public const string ItemCategory = "item_category";

    /// <summary>
    /// A supplier.
    /// </summary>
    public const string Supplier = "supplier";

    /// <summary>
    /// A named rule, narrowed by supplier and/or category.
    /// </summary>
    public const string Rule = "rule";

    /// <summary>
    /// Gets every scope.
    /// </summary>
    public static IReadOnlyList<string> All { get; } = [Tenant, ItemCategory, Supplier, Rule];

    /// <summary>
    /// Determines whether a rule of the scope names a supplier.
    /// </summary>
    /// <param name="scope">The scope.</param>
    /// <returns><see langword="true"/> for the supplier scope and the named rule.</returns>
    public static bool UsesSupplier(string? scope) => string.Equals(scope, Supplier, StringComparison.Ordinal) || string.Equals(scope, Rule, StringComparison.Ordinal);

    /// <summary>
    /// Determines whether a rule of the scope names an item category.
    /// </summary>
    /// <param name="scope">The scope.</param>
    /// <returns><see langword="true"/> for the category scope and the named rule.</returns>
    public static bool UsesCategory(string? scope) => string.Equals(scope, ItemCategory, StringComparison.Ordinal) || string.Equals(scope, Rule, StringComparison.Ordinal);

    /// <summary>
    /// Gives the specificity of a scope: the higher wins.
    /// </summary>
    /// <param name="scope">The scope.</param>
    /// <returns>1 for tenant, 2 for category, 3 for supplier, 4 for a rule, 0 for an unknown scope.</returns>
    public static int Specificity(string? scope) => scope switch
    {
        Tenant => 1,
        ItemCategory => 2,
        Supplier => 3,
        Rule => 4,
        _ => 0,
    };
}
