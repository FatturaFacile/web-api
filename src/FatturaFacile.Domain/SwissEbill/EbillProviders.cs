// <copyright file="EbillProviders.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.SwissEbill;

/// <summary>
/// The network access points of the Swiss eBill channel.
/// </summary>
public static class EbillProviders
{
    /// <summary>SIX Paynet, direct.</summary>
    public const string SixPaynetDirect = "six_paynet_direct";

    /// <summary>PostFinance eBill.</summary>
    public const string PostFinanceEbill = "postfinance_ebill";

    /// <summary>The local simulator: nothing leaves the installation.</summary>
    public const string SandboxSimulator = "sandbox_simulator";

    /// <summary>Gets every value.</summary>
    public static IReadOnlyList<string> All { get; } = [SixPaynetDirect, PostFinanceEbill, SandboxSimulator];
}
