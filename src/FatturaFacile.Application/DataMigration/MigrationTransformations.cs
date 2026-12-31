// <copyright file="MigrationTransformations.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.DataMigration;

/// <summary>How the values of a source file are written.</summary>
public sealed class MigrationTransformations
{
    /// <summary>Gets or sets the date format, in PHP notation ("d.m.Y").</summary>
    public string DateFormat { get; set; } = "Y-m-d";

    /// <summary>Gets or sets the decimal separator.</summary>
    public string DecimalSeparator { get; set; } = ".";

    /// <summary>Gets or sets the thousands separator.</summary>
    public string ThousandSeparator { get; set; } = string.Empty;

    /// <summary>Gets or sets the currency used when a row has none.</summary>
    public string CurrencyDefault { get; set; } = "EUR";
}
