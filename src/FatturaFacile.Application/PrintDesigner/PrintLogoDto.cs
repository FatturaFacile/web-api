// <copyright file="PrintLogoDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.PrintDesigner;

/// <summary>A logo stored for the letterhead profiles of the company.</summary>
public sealed class PrintLogoDto
{
    /// <summary>Gets the file name, the key of the download and delete routes.</summary>
    public string Name { get; init; } = string.Empty;

    /// <summary>Gets the path to store in the logo_asset_path or secondary_logo_path of a letterhead profile.</summary>
    public string Path { get; init; } = string.Empty;

    /// <summary>Gets the media type.</summary>
    public string ContentType { get; init; } = string.Empty;

    /// <summary>Gets the size in bytes.</summary>
    public long SizeBytes { get; init; }

    /// <summary>Gets when the logo was uploaded.</summary>
    public DateTimeOffset UploadedAt { get; init; }

    /// <summary>Gets a value indicating whether a letterhead profile uses the logo.</summary>
    public bool InUse { get; init; }
}
