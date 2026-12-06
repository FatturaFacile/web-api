// <copyright file="ContactAddressTypes.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Crm;

/// <summary>
/// The purposes of a contact address (Laravel "ContactAddress::TYPES").
/// </summary>
public static class ContactAddressTypes
{
    /// <summary>
    /// The billing address (the default purpose).
    /// </summary>
    public const string Billing = "billing";

    /// <summary>
    /// The shipping address.
    /// </summary>
    public const string Shipping = "shipping";

    /// <summary>
    /// The registered office.
    /// </summary>
    public const string Registered = "registered";

    /// <summary>
    /// Any other purpose.
    /// </summary>
    public const string Other = "other";

    private static readonly string[] AllTypes = [Billing, Shipping, Registered, Other];

    /// <summary>
    /// Gets every supported address type.
    /// </summary>
    public static IReadOnlyList<string> All => AllTypes;

    /// <summary>
    /// Determines whether an address type is supported (case-sensitive).
    /// </summary>
    /// <param name="type">The type.</param>
    /// <returns><see langword="true"/> for a supported type.</returns>
    public static bool IsValid(string? type) => type is not null && AllTypes.Contains(type, StringComparer.Ordinal);
}
