// <copyright file="ChartTemplateKeys.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Ledger;

/// <summary>
/// The keys of the standard charts of accounts a tenant can load in one step (Laravel "ChartTemplateCatalog").
/// </summary>
public static class ChartTemplateKeys
{
    /// <summary>
    /// The Swiss SME chart (Kontenrahmen KMU, Kaefer).
    /// </summary>
    public const string SwissSme = "ch_kmu_pme";

    /// <summary>
    /// The Italian chart (piano dei conti civilistico, Civil Code and OIC).
    /// </summary>
    public const string ItalianGeneral = "it_general_ledger";

    /// <summary>
    /// The French chart (plan comptable general).
    /// </summary>
    public const string FrenchPcg = "fr_pcg";

    /// <summary>
    /// The Spanish chart (Plan General de Contabilidad).
    /// </summary>
    public const string SpanishPgc = "es_pgc";

    /// <summary>
    /// The German DATEV chart SKR03.
    /// </summary>
    public const string GermanSkr03 = "de_skr03";

    /// <summary>
    /// The German DATEV chart SKR04.
    /// </summary>
    public const string GermanSkr04 = "de_skr04";

    /// <summary>
    /// Gets every template key, in the order the templates are listed.
    /// </summary>
    public static IReadOnlyList<string> All { get; } = [SwissSme, ItalianGeneral, FrenchPcg, SpanishPgc, GermanSkr03, GermanSkr04];

    /// <summary>
    /// Determines whether a value is a template key.
    /// </summary>
    /// <param name="value">The candidate.</param>
    /// <returns><see langword="true"/> when the value is a template key.</returns>
    public static bool IsKnown(string? value) => value is not null && All.Contains(value, StringComparer.Ordinal);
}
