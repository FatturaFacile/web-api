// <copyright file="MigrationColumnMapping.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.DataMigration;

/// <summary>Which column feeds a field.</summary>
public sealed class MigrationColumnMapping
{
    /// <summary>Gets or sets the column of the file.</summary>
    public string? SourceColumn { get; set; }

    /// <summary>Gets or sets a value indicating whether the field is mandatory.</summary>
    public bool Required { get; set; }

    /// <summary>Gets or sets the value used when the column is empty.</summary>
    public string? DefaultValue { get; set; }

    /// <summary>Gets or sets how sure the detection is, from 0 to 1.</summary>
    public decimal Confidence { get; set; }
}
