// <copyright file="AttachmentDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.CertifiedMail;

/// <summary>
/// An attachment of a message.
/// </summary>
public sealed class AttachmentDto
{
    /// <summary>Gets or sets the identifier.</summary>
    public Guid Id { get; set; }

    /// <summary>Gets or sets the file name.</summary>
    public string FileName { get; set; } = string.Empty;

    /// <summary>Gets or sets the media type.</summary>
    public string? MimeType { get; set; }

    /// <summary>Gets or sets the size.</summary>
    public long SizeBytes { get; set; }

    /// <summary>Gets or sets the checksum.</summary>
    public string Sha256 { get; set; } = string.Empty;

    /// <summary>Gets or sets the first characters of the text.</summary>
    public string? ExtractedTextPreview { get; set; }

    /// <summary>Gets or sets the kind.</summary>
    public string Kind { get; set; } = string.Empty;
}
