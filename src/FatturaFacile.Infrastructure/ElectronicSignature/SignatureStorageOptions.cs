// <copyright file="SignatureStorageOptions.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Infrastructure.ElectronicSignature;

/// <summary>Where the documents of the signature envelopes are kept.</summary>
public sealed class SignatureStorageOptions
{
    /// <summary>The configuration section.</summary>
    public const string SectionName = "SignatureStorage";

    /// <summary>Gets or sets the directory; empty for "App_Data/electronic-signature" next to the application. Keep it private: files are only served through the API after the token or the permission check.</summary>
    public string? Directory { get; set; }
}
