// <copyright file="SupplierContractTypes.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Procurement;

/// <summary>
/// The kinds of supplier contract (Laravel "in:framework,service_level,standard,blanket").
/// </summary>
public static class SupplierContractTypes
{
    /// <summary>
    /// A framework agreement (the default of the column).
    /// </summary>
    public const string Framework = "framework";

    /// <summary>
    /// A service level agreement.
    /// </summary>
    public const string ServiceLevel = "service_level";

    /// <summary>
    /// A standard contract.
    /// </summary>
    public const string Standard = "standard";

    /// <summary>
    /// A blanket purchase agreement.
    /// </summary>
    public const string Blanket = "blanket";

    /// <summary>
    /// Gets every type.
    /// </summary>
    public static IReadOnlyList<string> All { get; } = [Framework, ServiceLevel, Standard, Blanket];

    /// <summary>
    /// Determines whether a type is known (case-sensitive).
    /// </summary>
    /// <param name="type">The type.</param>
    /// <returns><see langword="true"/> for a known type.</returns>
    public static bool IsValid(string? type) => type is not null && All.Contains(type, StringComparer.Ordinal);
}
