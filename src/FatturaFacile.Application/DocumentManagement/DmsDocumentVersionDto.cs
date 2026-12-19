// <copyright file="DmsDocumentVersionDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json.Nodes;

namespace FatturaFacile.Application.DocumentManagement;

/// <summary>A version of the file of a document.</summary>
public sealed record DmsDocumentVersionDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the document.</summary>
    public Guid DocumentId { get; init; }

    /// <summary>Gets the number of the version.</summary>
    public int VersionNumber { get; init; }

    /// <summary>Gets the name of the uploaded file.</summary>
    public string OriginalName { get; init; } = string.Empty;

    /// <summary>Gets the content type.</summary>
    public string MimeType { get; init; } = string.Empty;

    /// <summary>Gets the size of the file in bytes.</summary>
    public long SizeBytes { get; init; }

    /// <summary>Gets the SHA-256 of the file.</summary>
    public string Sha256 { get; init; } = string.Empty;

    /// <summary>Gets a value indicating whether the version points at an attachment.</summary>
    public bool IsAttachmentReference { get; init; }

    /// <summary>Gets the comment of the upload.</summary>
    public string? Comment { get; init; }

    /// <summary>Gets who uploaded the version.</summary>
    public Guid? UploadedBy { get; init; }

    /// <summary>Gets where the version came from.</summary>
    public string Source { get; init; } = string.Empty;

    /// <summary>Gets a value indicating whether the version is locked.</summary>
    public bool IsLocked { get; init; }

    /// <summary>Gets the signature envelope that signed the version.</summary>
    public string? SignatureEnvelopeId { get; init; }

    /// <summary>Gets the number of the version this one restores.</summary>
    public int? RestoredFromVersion { get; init; }

    /// <summary>Gets a value indicating whether the file is kept in the encrypted vault.</summary>
    public bool InVault { get; init; }

    /// <summary>Gets the corrections of a scanned version.</summary>
    public JsonNode? CaptureMetadata { get; init; }

    /// <summary>Gets the status of the OCR job; empty until the OCR runs.</summary>
    public string? OcrStatus { get; init; }

    /// <summary>Gets when the version was uploaded.</summary>
    public DateTime? CreatedAt { get; init; }
}
