// <copyright file="ContractKinds.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.ContractAuthoring;

/// <summary>
/// The kinds of contract the authoring tools work on: customer contracts are the service contracts, supplier contracts the
/// framework agreements of procurement.
/// </summary>
public static class ContractKinds
{
    /// <summary>The value "customer".</summary>
    public const string Customer = "customer";

    /// <summary>The value "supplier".</summary>
    public const string Supplier = "supplier";

    /// <summary>The route constraint that accepts only the known kinds.</summary>
    public const string RoutePattern = "regex(^(customer|supplier)$)";

    /// <summary>Gets every accepted value.</summary>
    public static IReadOnlyList<string> All { get; } = [Customer, Supplier];
}
