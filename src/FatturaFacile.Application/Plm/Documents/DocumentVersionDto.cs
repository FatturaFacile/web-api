// <copyright file="DocumentVersionDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Plm.Documents;

/// <summary>The file metadata of a version; the storage path is never exposed.</summary>
public sealed record DocumentVersionDto
{
    /// <summary>Gets the version number.</summary>
    public int Version { get; init; }

    /// <summary>Gets the file name.</summary>
    public string FileName { get; init; } = string.Empty;

    /// <summary>Gets the extension.</summary>
    public string Extension { get; init; } = string.Empty;

    /// <summary>Gets the MIME type.</summary>
    public string? MimeType { get; init; }

    /// <summary>Gets the size.</summary>
    public long SizeBytes { get; init; }

    /// <summary>Gets the checksum.</summary>
    public string ChecksumSha256 { get; init; } = string.Empty;

    /// <summary>Gets the note.</summary>
    public string? ChangeNote { get; init; }

    /// <summary>Gets the uploader.</summary>
    public Guid? UploadedBy { get; init; }

    /// <summary>Gets a value indicating whether a browser may show the file inline.</summary>
    public bool Previewable { get; init; }

    /// <summary>Gets the upload time.</summary>
    public DateTime? CreatedAt { get; init; }
}
