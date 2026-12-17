// <copyright file="EvidenceDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Quality.Evidence;

/// <summary>The metadata of an evidence file; the content is served by the file route.</summary>
public sealed record EvidenceDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the non-conformity.</summary>
    public Guid? NonconformityId { get; init; }

    /// <summary>Gets the action.</summary>
    public Guid? CapaActionId { get; init; }

    /// <summary>Gets the kind.</summary>
    public string Kind { get; init; } = string.Empty;

    /// <summary>Gets the uploaded file name.</summary>
    public string OriginalName { get; init; } = string.Empty;

    /// <summary>Gets the content type.</summary>
    public string MimeType { get; init; } = string.Empty;

    /// <summary>Gets the size in bytes.</summary>
    public long SizeBytes { get; init; }

    /// <summary>Gets the caption.</summary>
    public string? Caption { get; init; }

    /// <summary>Gets a value indicating whether the file is an image.</summary>
    public bool IsImage { get; init; }

    /// <summary>Gets the uploading user.</summary>
    public Guid? UploadedBy { get; init; }

    /// <summary>Gets the upload time.</summary>
    public DateTime? CreatedAt { get; init; }

    /// <summary>Gets the address of the content.</summary>
    public string FileUrl { get; init; } = string.Empty;
}
