// <copyright file="FiscalTerminalProviders.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.FiscalPrinters;

/// <summary>The payment terminal providers.</summary>
public static class FiscalTerminalProviders
{
    /// <summary>Gets every provider.</summary>
    public static IReadOnlyList<string> All { get; } = ["WorldlineEp2", "SixEp2", "PostFinance", "Nexi", "SumUp", "StripeTerminal", "TwintQr"];
}
