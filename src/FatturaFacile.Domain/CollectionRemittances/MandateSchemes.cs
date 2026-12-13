// <copyright file="MandateSchemes.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.CollectionRemittances;

/// <summary>The direct debit schemes.</summary>
public static class MandateSchemes
{
    /// <summary>SEPA Direct Debit Core.</summary>
    public const string SepaCore = "SEPA_SDD_CORE";

    /// <summary>SEPA Direct Debit B2B.</summary>
    public const string SepaB2B = "SEPA_SDD_B2B";

    /// <summary>Swiss LSV+.</summary>
    public const string LsvPlus = "CH_LSV_PLUS";

    /// <summary>PostFinance BDD.</summary>
    public const string Bdd = "CH_POSTFINANCE_BDD";

    /// <summary>Gets every scheme.</summary>
    public static IReadOnlyList<string> All { get; } = [SepaCore, SepaB2B, LsvPlus, Bdd];

    /// <summary>Tells whether a scheme is a SEPA one.</summary>
    /// <param name="scheme">The scheme.</param>
    /// <returns>Whether it is SEPA.</returns>
    public static bool IsSepa(string scheme) =>
        string.Equals(scheme, SepaCore, StringComparison.Ordinal) || string.Equals(scheme, SepaB2B, StringComparison.Ordinal);
}
