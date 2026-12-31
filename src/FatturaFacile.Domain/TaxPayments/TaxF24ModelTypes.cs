// <copyright file="TaxF24ModelTypes.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.TaxPayments;

/// <summary>The layouts of the Modello F24.</summary>
public static class TaxF24ModelTypes
{
    /// <summary>Ordinary model.</summary>
    public const string Ordinario = "ordinario";

    /// <summary>Simplified model, without offsets.</summary>
    public const string Semplificato = "semplificato";

    /// <summary>Excise model.</summary>
    public const string Accise = "accise";

    /// <summary>Gets every value.</summary>
    public static IReadOnlyList<string> All { get; } = [Ordinario, Semplificato, Accise];

    /// <summary>Gets the sections a layout allows.</summary>
    /// <param name="model">The layout.</param>
    /// <returns>The sections.</returns>
    public static IReadOnlyList<string> AllowedSections(string model) => model switch
    {
        Semplificato => [TaxF24Sections.Erario, TaxF24Sections.Regioni, TaxF24Sections.ImuAndLocalTaxes],
        Accise => [TaxF24Sections.Erario],
        _ => TaxF24Sections.All,
    };

    /// <summary>Determines whether a layout accepts offset credits.</summary>
    /// <param name="model">The layout.</param>
    /// <returns><see langword="true"/> for the ordinary model.</returns>
    public static bool AllowsOffsets(string model) => string.Equals(model, Ordinario, StringComparison.Ordinal);
}
