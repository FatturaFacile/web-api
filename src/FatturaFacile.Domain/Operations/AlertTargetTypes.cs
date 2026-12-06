// <copyright file="AlertTargetTypes.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Operations;

/// <summary>
/// Entities an <see cref="Alert"/> can be attached to (Laravel "Alert::TARGET_TYPES"). The API exchanges the alias;
/// the database stores the polymorphic type exactly as the Laravel application does (the model class name), so
/// existing rows and the JSON contract stay compatible.
/// </summary>
public static class AlertTargetTypes
{
    /// <summary>
    /// The contact alias.
    /// </summary>
    public const string Contact = "contact";

    /// <summary>
    /// The invoice alias.
    /// </summary>
    public const string Invoice = "invoice";

    /// <summary>
    /// The quote alias.
    /// </summary>
    public const string Quote = "quote";

    /// <summary>
    /// The sales order alias.
    /// </summary>
    public const string SalesOrder = "sales_order";

    /// <summary>
    /// The delivery note alias.
    /// </summary>
    public const string DeliveryNote = "delivery_note";

    private static readonly Dictionary<string, string> StoredTypes = new(StringComparer.Ordinal)
    {
        [Contact] = @"App\Models\Contact",
        [Invoice] = @"App\Models\Invoice",
        [Quote] = @"App\Models\Quote",
        [SalesOrder] = @"App\Models\SalesOrder",
        [DeliveryNote] = @"App\Models\DeliveryNote",
    };

    /// <summary>
    /// Gets the supported aliases.
    /// </summary>
    public static IReadOnlyCollection<string> Aliases => StoredTypes.Keys;

    /// <summary>
    /// Determines whether an alias is supported (case-sensitive).
    /// </summary>
    /// <param name="alias">The alias.</param>
    /// <returns><see langword="true"/> for a supported alias.</returns>
    public static bool IsValid(string? alias) => alias is not null && StoredTypes.ContainsKey(alias);

    /// <summary>
    /// Gets the stored polymorphic type of an alias.
    /// </summary>
    /// <param name="alias">The alias.</param>
    /// <returns>The stored type, or <see langword="null"/> for an unknown alias.</returns>
    public static string? ToStoredType(string? alias) =>
        alias is not null && StoredTypes.TryGetValue(alias, out var stored) ? stored : null;

    /// <summary>
    /// Gets the alias of a stored polymorphic type.
    /// </summary>
    /// <param name="storedType">The stored type.</param>
    /// <returns>The alias, or <see langword="null"/> for an unknown or missing type.</returns>
    public static string? ToAlias(string? storedType) =>
        storedType is null ? null : StoredTypes.FirstOrDefault(pair => string.Equals(pair.Value, storedType, StringComparison.Ordinal)).Key;
}
