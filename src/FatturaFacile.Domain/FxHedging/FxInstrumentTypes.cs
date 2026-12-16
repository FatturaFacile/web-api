// <copyright file="FxInstrumentTypes.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.FxHedging;

/// <summary>The hedging instruments of a derivative contract (Laravel "InstrumentType").</summary>
public static class FxInstrumentTypes
{
    /// <summary>A forward outright.</summary>
    public const string ForwardOutright = "fx_forward_outright";

    /// <summary>An FX swap; it needs the spot rate at inception.</summary>
    public const string Swap = "fx_swap";

    /// <summary>An option collar with a cap and a floor.</summary>
    public const string OptionCollar = "fx_option_collar";

    /// <summary>Gets every instrument.</summary>
    public static IReadOnlyList<string> All { get; } = [ForwardOutright, Swap, OptionCollar];
}
