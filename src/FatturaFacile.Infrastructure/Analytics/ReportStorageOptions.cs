// <copyright file="ReportStorageOptions.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Infrastructure.Analytics;

/// <summary>Where the files of the exports are kept.</summary>
public sealed class ReportStorageOptions
{
    /// <summary>The configuration section.</summary>
    public const string SectionName = "Analytics:Storage";

    /// <summary>Gets or sets the root directory; "App_Data/analytics" under the application when empty.</summary>
    public string? Directory { get; set; }
}
