// <copyright file="FiscalEngineOptions.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.FiscalEngine;

/// <summary>
/// The settings of the fiscal engine (Laravel "config/fiscal_engine.php").
/// </summary>
public sealed class FiscalEngineOptions
{
    /// <summary>The configuration section.</summary>
    public const string SectionName = "FiscalEngine";

    /// <summary>Gets or sets a value indicating whether the preventive XML check runs.</summary>
    public bool PreflightEnabled { get; set; } = true;

    /// <summary>Gets the schema identifiers that are skipped.</summary>
    public IList<string> DisabledSchemas { get; } = [];
}
