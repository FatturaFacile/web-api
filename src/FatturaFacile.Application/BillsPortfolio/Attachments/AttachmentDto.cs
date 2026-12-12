// <copyright file="AttachmentDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.BillsPortfolio.Attachments;

/// <summary>A stored scan of an effect.</summary>
public sealed record AttachmentDto
{
    /// <summary>Gets the scan.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the effect.</summary>
    public Guid EffectId { get; init; }

    /// <summary>Gets the side.</summary>
    public string Side { get; init; } = string.Empty;

    /// <summary>Gets the name of the uploaded file.</summary>
    public string OriginalName { get; init; } = string.Empty;

    /// <summary>Gets the MIME type.</summary>
    public string MimeType { get; init; } = string.Empty;

    /// <summary>Gets the size in bytes.</summary>
    public int SizeBytes { get; init; }

    /// <summary>Gets the SHA-256 digest.</summary>
    public string Sha256 { get; init; } = string.Empty;

    /// <summary>Gets when the scan was stored.</summary>
    public DateTime? CreatedAt { get; init; }
}
