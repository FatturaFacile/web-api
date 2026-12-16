// <copyright file="ExchangeRateProviders.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Settings;

/// <summary>The feeds the official exchange rates are read from.</summary>
public static class ExchangeRateProviders
{
    /// <summary>The European Central Bank daily reference rates.</summary>
    public const string Ecb = "ecb";

    /// <summary>The Swiss National Bank daily rates.</summary>
    public const string Snb = "snb";

    /// <summary>The monthly average rates of the Swiss tax administration.</summary>
    public const string Estv = "estv";

    /// <summary>Gets every provider.</summary>
    public static IReadOnlyList<string> All { get; } = [Ecb, Snb, Estv];

    /// <summary>Gets the providers a synchronisation uses when none is named.</summary>
    public static IReadOnlyList<string> Default { get; } = [Ecb, Snb];
}
