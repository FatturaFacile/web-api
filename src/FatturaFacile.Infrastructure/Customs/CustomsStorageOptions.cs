// <copyright file="CustomsStorageOptions.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Infrastructure.Customs;

/// <summary>Where the files of the customs module are kept.</summary>
public sealed class CustomsStorageOptions
{
    /// <summary>The configuration section.</summary>
    public const string SectionName = "Customs:Storage";

    /// <summary>Gets or sets the directory; "App_Data/customs" under the application when empty.</summary>
    public string? Directory { get; set; }
}
