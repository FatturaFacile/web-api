// <copyright file="DossierKinds.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.BillsPortfolio;

/// <summary>
/// Why an effect came back (Laravel "DossierKind").
/// </summary>
public static class DossierKinds
{
    /// <summary>Recalled from the bank.</summary>
    public const string Recall = "RICHIAMO";

    /// <summary>Unpaid.</summary>
    public const string Unpaid = "INSOLUTO";

    /// <summary>Protested.</summary>
    public const string Protest = "PROTESTATO";

    /// <summary>Gets every kind.</summary>
    public static IReadOnlyList<string> All { get; } = [Recall, Unpaid, Protest];

    /// <summary>Gets the status the effect takes.</summary>
    /// <param name="kind">The kind.</param>
    /// <returns>The status.</returns>
    public static string StatusOf(string kind) => kind switch
    {
        Recall => EffectStatuses.Recalled,
        Unpaid => EffectStatuses.Unpaid,
        _ => EffectStatuses.Protested,
    };

    /// <summary>Tells whether the customer loses the commercial credit: unpaid and protest block it, a recall does not.</summary>
    /// <param name="kind">The kind.</param>
    /// <returns><see langword="true"/> when credit is blocked.</returns>
    public static bool BlocksCredit(string kind) => !string.Equals(kind, Recall, StringComparison.Ordinal);
}
