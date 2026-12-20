// <copyright file="DocumentSignatureDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.DocumentTrust;

/// <summary>The signature of the content of a document.</summary>
public sealed record DocumentSignatureDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the kind of document that was signed.</summary>
    public string DocumentType { get; init; } = string.Empty;

    /// <summary>Gets the document that was signed.</summary>
    public Guid DocumentId { get; init; }

    /// <summary>Gets the driver that signed.</summary>
    public string Driver { get; init; } = string.Empty;

    /// <summary>Gets the format of the signature.</summary>
    public string Format { get; init; } = string.Empty;

    /// <summary>Gets the SHA-256 of the signed content.</summary>
    public string ContentSha256 { get; init; } = string.Empty;

    /// <summary>Gets the signature.</summary>
    public string Signature { get; init; } = string.Empty;

    /// <summary>Gets who signed.</summary>
    public Guid? CreatedBy { get; init; }

    /// <summary>Gets when the document was signed.</summary>
    public DateTime? CreatedAt { get; init; }
}
