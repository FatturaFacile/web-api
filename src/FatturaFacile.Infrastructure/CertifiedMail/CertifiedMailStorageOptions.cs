// <copyright file="CertifiedMailStorageOptions.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Infrastructure.CertifiedMail;

/// <summary>Where the preserved envelopes are kept.</summary>
public sealed class CertifiedMailStorageOptions
{
    /// <summary>The configuration section.</summary>
    public const string SectionName = "CertifiedMailStorage";

    /// <summary>Gets or sets the root directory; empty means "App_Data/certified-mail".</summary>
    public string? Directory { get; set; }
}
