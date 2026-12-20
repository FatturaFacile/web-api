// <copyright file="PreservationRecordDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.DocumentTrust;

/// <summary>The proof that a document was handed to the preservation.</summary>
public sealed record PreservationRecordDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the kind of document.</summary>
    public string DocumentType { get; init; } = string.Empty;

    /// <summary>Gets the document.</summary>
    public Guid DocumentId { get; init; }

    /// <summary>Gets who keeps the document.</summary>
    public string Provider { get; init; } = string.Empty;

    /// <summary>Gets the state of the preservation.</summary>
    public string Status { get; init; } = string.Empty;

    /// <summary>Gets the reference given by the provider.</summary>
    public string? Reference { get; init; }

    /// <summary>Gets the SHA-256 of the content that was preserved.</summary>
    public string ContentSha256 { get; init; } = string.Empty;

    /// <summary>Gets when the document was preserved.</summary>
    public DateTime? CreatedAt { get; init; }
}
