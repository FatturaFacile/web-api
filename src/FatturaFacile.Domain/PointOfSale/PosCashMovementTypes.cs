// <copyright file="PosCashMovementTypes.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.PointOfSale;

/// <summary>Kinds of mid-shift drawer movement.</summary>
public static class PosCashMovementTypes
{
    /// <summary>Cash put in.</summary>
    public const string CashIn = "cash_in";

    /// <summary>Cash paid out.</summary>
    public const string CashOut = "cash_out";

    /// <summary>Cash moved to the safe.</summary>
    public const string SafeDrop = "safe_drop";

    /// <summary>Gets every type.</summary>
    public static IReadOnlyList<string> All { get; } = [CashIn, CashOut, SafeDrop];
}
