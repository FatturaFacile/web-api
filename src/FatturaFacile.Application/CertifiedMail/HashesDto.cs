// <copyright file="HashesDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.CertifiedMail;

/// <summary>
/// The checksums of the preserved envelope.
/// </summary>
public sealed class HashesDto
{
    /// <summary>Gets or sets the raw message.</summary>
    public string? Eml { get; set; }

    /// <summary>Gets or sets the original message.</summary>
    public string? Postacert { get; set; }

    /// <summary>Gets or sets the daticert.xml.</summary>
    public string? Daticert { get; set; }

    /// <summary>Gets or sets the signature.</summary>
    public string? Signature { get; set; }
}
