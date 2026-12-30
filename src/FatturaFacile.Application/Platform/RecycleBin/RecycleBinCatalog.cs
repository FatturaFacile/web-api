// <copyright file="RecycleBinCatalog.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Platform.RecycleBin;

/// <summary>
/// The allowlist of record types the recycle bin handles. A type outside it can never be listed, restored or destroyed.
/// </summary>
public static class RecycleBinCatalog
{
    /// <summary>Contacts.</summary>
    public const string Contacts = "contacts";

    /// <summary>Catalog products.</summary>
    public const string Products = "products";

    /// <summary>Quotes.</summary>
    public const string Quotes = "quotes";

    /// <summary>Invoices: fiscal records, restored but never destroyed.</summary>
    public const string Invoices = "invoices";

    /// <summary>Gets the types.</summary>
    public static IReadOnlyList<string> Types { get; } = [Contacts, Products, Quotes, Invoices];

    /// <summary>Determines whether a type is handled.</summary>
    /// <param name="type">The type.</param>
    /// <returns><see langword="true"/> when handled.</returns>
    public static bool Has(string type) => Types.Contains(type, StringComparer.Ordinal);

    /// <summary>Determines whether records of a type may be destroyed for good.</summary>
    /// <param name="type">The type.</param>
    /// <returns><see langword="true"/> when purgeable.</returns>
    public static bool IsPurgeable(string type) => Has(type) && !string.Equals(type, Invoices, StringComparison.Ordinal);
}
