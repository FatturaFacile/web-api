// <copyright file="CollectionBatchTypes.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.CollectionRemittances;

/// <summary>The kinds of remittance.</summary>
public static class CollectionBatchTypes
{
    /// <summary>Italian Ri.Ba.</summary>
    public const string CbiRiba = "CBI_RIBA";

    /// <summary>SEPA direct debit (pain.008).</summary>
    public const string SepaSdd = "SEPA_SDD_PAIN_008";

    /// <summary>Swiss LSV+.</summary>
    public const string LsvPlus = "CH_LSV_PLUS";

    /// <summary>PostFinance BDD.</summary>
    public const string Bdd = "CH_POSTFINANCE_BDD";

    /// <summary>Invoice advance "salvo buon fine".</summary>
    public const string InvoiceAdvance = "INVOICE_ADVANCE_SBF";

    /// <summary>Factoring without recourse.</summary>
    public const string FactoringProSoluto = "FACTORING_PRO_SOLUTO";

    /// <summary>Factoring with recourse.</summary>
    public const string FactoringProSolvendo = "FACTORING_PRO_SOLVENDO";

    /// <summary>Gets every type.</summary>
    public static IReadOnlyList<string> All { get; } = [CbiRiba, SepaSdd, LsvPlus, Bdd, InvoiceAdvance, FactoringProSoluto, FactoringProSolvendo];

    /// <summary>Tells whether a type collects with a mandate.</summary>
    /// <param name="type">The type.</param>
    /// <returns>Whether it is a direct debit.</returns>
    public static bool IsDirectDebit(string type) => string.Equals(type, SepaSdd, StringComparison.Ordinal) || string.Equals(type, LsvPlus, StringComparison.Ordinal) || string.Equals(type, Bdd, StringComparison.Ordinal);

    /// <summary>Gets the types a country can remit; Liechtenstein follows Switzerland.</summary>
    /// <param name="country">The country code.</param>
    /// <returns>The types, empty for another country.</returns>
    public static IReadOnlyList<string> For(string country) => country?.ToUpperInvariant() switch
    {
        "IT" => [CbiRiba, SepaSdd, InvoiceAdvance, FactoringProSoluto, FactoringProSolvendo],
        "CH" or "LI" => [LsvPlus, Bdd, InvoiceAdvance, FactoringProSoluto, FactoringProSolvendo],
        _ => [],
    };

    /// <summary>Gets the formats of the return files of a country.</summary>
    /// <param name="country">The country code.</param>
    /// <returns>The formats.</returns>
    public static IReadOnlyList<string> ReturnFormats(string country) =>
        string.Equals(country, "CH", StringComparison.OrdinalIgnoreCase) || string.Equals(country, "LI", StringComparison.OrdinalIgnoreCase) ? ["lsv", "camt054", "pain002"] : ["cbi", "camt054", "pain002"];
}
