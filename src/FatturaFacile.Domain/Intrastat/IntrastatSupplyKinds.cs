// <copyright file="IntrastatSupplyKinds.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Intrastat;

/// <summary>What a supply is: goods (sections 1 and 2) or services (sections 3 and 4).</summary>
public static class IntrastatSupplyKinds
{
    /// <summary>A supply of goods.</summary>
    public const string Goods = "goods";

    /// <summary>A supply of services.</summary>
    public const string Services = "services";

    /// <summary>Gets every value.</summary>
    public static IReadOnlyList<string> All { get; } = [Goods, Services];
}
