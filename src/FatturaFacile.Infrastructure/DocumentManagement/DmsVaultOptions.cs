// <copyright file="DmsVaultOptions.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Infrastructure.DocumentManagement;

/// <summary>The settings of the encrypted vault of the document manager.</summary>
public sealed class DmsVaultOptions
{
    /// <summary>The configuration section.</summary>
    public const string SectionName = "DocumentVault";

    /// <summary>Gets or sets the directory; empty for "App_Data/dms-vault" next to the application.</summary>
    public string? Directory { get; set; }

    /// <summary>Gets or sets the master key, 32 bytes in base64; empty creates a random key in "vault.key" inside the directory.</summary>
    public string? MasterKey { get; set; }
}
