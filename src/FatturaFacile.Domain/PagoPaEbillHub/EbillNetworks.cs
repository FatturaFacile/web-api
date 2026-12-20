// <copyright file="EbillNetworks.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.PagoPaEbillHub;

/// <summary>The networks a biller profile sends eBills through.</summary>
public static class EbillNetworks
{
    /// <summary>SIX Paynet.</summary>
    public const string SixPaynet = "six_paynet";

    /// <summary>PostFinance.</summary>
    public const string Postfinance = "postfinance";

    /// <summary>Gets every value.</summary>
    public static IReadOnlyList<string> All { get; } = [SixPaynet, Postfinance];
}
