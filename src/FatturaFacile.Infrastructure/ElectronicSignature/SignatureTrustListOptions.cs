// <copyright file="SignatureTrustListOptions.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Infrastructure.ElectronicSignature;

/// <summary>Where the trusted lists are published and how much of them is read.</summary>
public sealed class SignatureTrustListOptions
{
    /// <summary>The configuration section.</summary>
    public const string SectionName = "SignatureTrustLists";

    /// <summary>Gets or sets the address of the European list of trusted lists (it points to the lists of the member states).</summary>
    public string? EuUrl { get; set; } = "https://ec.europa.eu/tools/lotl/eu-lotl.xml";

    /// <summary>Gets or sets the address of the Swiss trusted list; empty until the operator sets it, which makes the synchronisation of the list fail with a clear message.</summary>
    public string? ChUrl { get; set; }

    /// <summary>Gets or sets how many lists a pointer list may lead to.</summary>
    public int MaxDocuments { get; set; } = 60;

    /// <summary>Gets or sets the largest list in bytes.</summary>
    public int MaxBytes { get; set; } = 40 * 1024 * 1024;

    /// <summary>Gets or sets how long a download may take, in seconds.</summary>
    public int TimeoutSeconds { get; set; } = 60;
}
