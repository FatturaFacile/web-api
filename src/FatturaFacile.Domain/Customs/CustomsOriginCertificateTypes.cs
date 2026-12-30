// <copyright file="CustomsOriginCertificateTypes.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Customs;

/// <summary>The movement certificates that prove preferential origin.</summary>
public static class CustomsOriginCertificateTypes
{
    /// <summary>EUR.1, bilateral free trade agreements.</summary>
    public const string Eur1 = "eur1";

    /// <summary>EUR-MED, Pan-Euro-Mediterranean cumulation.</summary>
    public const string EurMed = "eur_med";

    /// <summary>A.TR, the customs union of the EU and Turkey.</summary>
    public const string Atr = "atr";

    /// <summary>Gets every type.</summary>
    public static IReadOnlyList<string> All { get; } = [Eur1, EurMed, Atr];

    /// <summary>Gets the proof type code of the free trade agreement catalogue.</summary>
    /// <param name="type">The type.</param>
    /// <returns>The code.</returns>
    public static string ProofCode(string type) => type switch
    {
        Eur1 => "EUR1",
        EurMed => "EUR_MED",
        _ => "ATR",
    };

    /// <summary>Gets the prefix of the numbers the company gives.</summary>
    /// <param name="type">The type.</param>
    /// <returns>The prefix.</returns>
    public static string NumberPrefix(string type) => type switch
    {
        Eur1 => "EUR1",
        EurMed => "EURMED",
        _ => "ATR",
    };
}
