// <copyright file="AssociationStorageOptions.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Infrastructure.Associations;

/// <summary>Where the private files of the associations module are kept.</summary>
public sealed class AssociationStorageOptions
{
    /// <summary>The configuration section.</summary>
    public const string SectionName = "AssociationStorage";

    /// <summary>Gets or sets the root directory; empty means "App_Data/associations".</summary>
    public string? Directory { get; set; }
}
