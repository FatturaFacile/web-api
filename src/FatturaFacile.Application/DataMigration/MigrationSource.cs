// <copyright file="MigrationSource.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.DataMigration;

/// <summary>A system data is migrated from.</summary>
/// <param name="Code">The code.</param>
/// <param name="Jurisdiction">"CH", "IT" or "CROSS_BORDER".</param>
/// <param name="Extensions">The accepted file kinds.</param>
/// <param name="DefaultEntities">The entities usually migrated from it.</param>
public sealed record MigrationSource(string Code, string Jurisdiction, IReadOnlyList<string> Extensions, IReadOnlyList<string> DefaultEntities)
{
    /// <summary>Gets the default currency.</summary>
    public string DefaultCurrency => string.Equals(Jurisdiction, "CH", StringComparison.Ordinal) ? "CHF" : "EUR";

    /// <summary>Gets the default value transformations.</summary>
    /// <returns>A new object.</returns>
    public MigrationTransformations Transformations() => Jurisdiction switch
    {
        "CH" => new() { DateFormat = "d.m.Y", DecimalSeparator = ".", ThousandSeparator = "'", CurrencyDefault = "CHF" },
        "IT" => new() { DateFormat = "d/m/Y", DecimalSeparator = ",", ThousandSeparator = ".", CurrencyDefault = "EUR" },
        _ => new(),
    };
}
