// <copyright file="PrintLetterheadProfileDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;

namespace FatturaFacile.Application.PrintDesigner;

/// <summary>A letterhead profile as the API shows it.</summary>
public sealed class PrintLetterheadProfileDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the brand name.</summary>
    public string BrandName { get; init; } = string.Empty;

    /// <summary>Gets the path of the logo.</summary>
    public string? LogoAssetPath { get; init; }

    /// <summary>Gets the path of the secondary logo.</summary>
    public string? SecondaryLogoPath { get; init; }

    /// <summary>Gets the header.</summary>
    public JsonElement? HeaderHtmlJson { get; init; }

    /// <summary>Gets the footer.</summary>
    public JsonElement? FooterHtmlJson { get; init; }

    /// <summary>Gets the primary colour.</summary>
    public string? PrimaryColorHex { get; init; }

    /// <summary>Gets the accent colour.</summary>
    public string? AccentColorHex { get; init; }

    /// <summary>Gets the IBAN of the account in Swiss francs.</summary>
    public string? IbanChf { get; init; }

    /// <summary>Gets the IBAN of the account in euro.</summary>
    public string? IbanEur { get; init; }

    /// <summary>Gets the QR-IBAN.</summary>
    public string? QrIban { get; init; }

    /// <summary>Gets a value indicating whether the profile is the default.</summary>
    public bool IsDefault { get; init; }
}
