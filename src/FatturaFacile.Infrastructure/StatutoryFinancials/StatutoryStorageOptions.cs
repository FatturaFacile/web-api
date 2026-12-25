// <copyright file="StatutoryStorageOptions.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Infrastructure.StatutoryFinancials;

/// <summary>Where the documents of the statutory financial statements are kept.</summary>
public sealed class StatutoryStorageOptions
{
    /// <summary>The configuration section.</summary>
    public const string SectionName = "StatutoryFinancials:Storage";

    /// <summary>Gets or sets the directory; empty uses "App_Data/statutory-financials" beside the application.</summary>
    public string? Directory { get; set; }
}
