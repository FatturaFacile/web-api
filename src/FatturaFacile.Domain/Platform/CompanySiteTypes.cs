// <copyright file="CompanySiteTypes.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Platform;

/// <summary>The types of a company site.</summary>
public static class CompanySiteTypes
{
    /// <summary>The headquarters.</summary>
    public const string Headquarters = "headquarters";

    /// <summary>A branch, the default.</summary>
    public const string Branch = "branch";

    /// <summary>A plant.</summary>
    public const string Plant = "plant";

    /// <summary>A warehouse.</summary>
    public const string Warehouse = "warehouse";

    /// <summary>An office.</summary>
    public const string Office = "office";

    /// <summary>Gets every type.</summary>
    public static IReadOnlyList<string> All { get; } = [Headquarters, Branch, Plant, Warehouse, Office];
}
