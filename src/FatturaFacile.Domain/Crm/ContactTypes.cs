// <copyright file="ContactTypes.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Crm;

/// <summary>
/// The relationship types of a contact (Laravel "App\Enums\ContactType").
/// </summary>
public static class ContactTypes
{
    /// <summary>
    /// The client type.
    /// </summary>
    public const string Client = "client";

    /// <summary>
    /// The customer type.
    /// </summary>
    public const string Customer = "customer";

    /// <summary>
    /// The supplier type.
    /// </summary>
    public const string Supplier = "supplier";

    /// <summary>
    /// The type of a contact that is both customer and supplier.
    /// </summary>
    public const string Both = "both";

    /// <summary>
    /// The lead type.
    /// </summary>
    public const string Lead = "lead";

    private static readonly string[] AllTypes = [Client, Customer, Supplier, Both, Lead];

    private static readonly string[] ClientSideTypes = [Customer, Client, Both];

    private static readonly string[] SupplierSideTypes = [Supplier, Both];

    /// <summary>
    /// Gets every supported type.
    /// </summary>
    public static IReadOnlyList<string> All => AllTypes;

    /// <summary>
    /// Gets the types listed as clients ("customer", "client" and "both").
    /// </summary>
    public static IReadOnlyList<string> ClientSide => ClientSideTypes;

    /// <summary>
    /// Gets the types listed as suppliers ("supplier" and "both").
    /// </summary>
    public static IReadOnlyList<string> SupplierSide => SupplierSideTypes;

    /// <summary>
    /// Determines whether a type is supported (case-sensitive).
    /// </summary>
    /// <param name="type">The type.</param>
    /// <returns><see langword="true"/> for a supported type.</returns>
    public static bool IsValid(string? type) => type is not null && AllTypes.Contains(type, StringComparer.Ordinal);
}
