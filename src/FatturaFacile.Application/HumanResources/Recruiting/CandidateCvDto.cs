// <copyright file="CandidateCvDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.HumanResources.Recruiting;

/// <summary>The CV stored for a candidate application.</summary>
public sealed record CandidateCvDto
{
    /// <summary>Gets the original file name.</summary>
    public string FileName { get; init; } = string.Empty;

    /// <summary>Gets the content type.</summary>
    public string MimeType { get; init; } = string.Empty;

    /// <summary>Gets the size in bytes.</summary>
    public long SizeBytes { get; init; }

    /// <summary>Gets the route the CV is downloaded from.</summary>
    public string DownloadUrl { get; init; } = string.Empty;
}
