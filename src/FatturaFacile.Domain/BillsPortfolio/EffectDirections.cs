// <copyright file="EffectDirections.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.BillsPortfolio;

/// <summary>
/// The side of an effect: held from a customer or issued to a supplier.
/// </summary>
public static class EffectDirections
{
    /// <summary>A receivable effect.</summary>
    public const string Receivable = "ATTIVO";

    /// <summary>A payable effect.</summary>
    public const string Payable = "PASSIVO";

    /// <summary>Gets every direction.</summary>
    public static IReadOnlyList<string> All { get; } = [Receivable, Payable];
}
