// <copyright file="PeppolXmlDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.MultiCountryTaxEngine;

/// <summary>A UBL 2.1 document built from a resolution.</summary>
public sealed class PeppolXmlDto
{
    /// <summary>Gets or sets the document.</summary>
    public string Xml { get; set; } = string.Empty;

    /// <summary>Gets or sets the SHA-256 digest of the document.</summary>
    public string Sha256Hash { get; set; } = string.Empty;

    /// <summary>Gets or sets the Peppol profile.</summary>
    public string ProfileId { get; set; } = string.Empty;
}
