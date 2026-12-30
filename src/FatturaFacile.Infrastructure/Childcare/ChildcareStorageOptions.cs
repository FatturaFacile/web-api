// <copyright file="ChildcareStorageOptions.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Infrastructure.Childcare;

/// <summary>Where the private files of the childcare module are kept.</summary>
public sealed class ChildcareStorageOptions
{
    /// <summary>The configuration section.</summary>
    public const string SectionName = "ChildcareStorage";

    /// <summary>Gets or sets the root directory; empty means "App_Data/childcare".</summary>
    public string? Directory { get; set; }
}
