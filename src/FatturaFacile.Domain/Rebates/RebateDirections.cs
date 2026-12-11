// <copyright file="RebateDirections.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Rebates;

/// <summary>
/// Who owes the rebate of an agreement (Laravel "RebateAgreement::Directions").
/// </summary>
public static class RebateDirections
{
    /// <summary>The company owes the rebate to a customer.</summary>
    public const string Sales = "sales";

    /// <summary>A supplier owes the rebate to the company.</summary>
    public const string Purchase = "purchase";

    /// <summary>Gets every accepted value.</summary>
    public static IReadOnlyList<string> All { get; } = [Sales, Purchase];
}
