// <copyright file="OcrJobDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.OcrExtraction;

/// <summary>An extraction job.</summary>
public sealed record OcrJobDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the document of the document manager.</summary>
    public Guid DmsDocumentId { get; init; }

    /// <summary>Gets the state.</summary>
    public string Status { get; init; } = string.Empty;

    /// <summary>Gets where the document came from.</summary>
    public string SourceChannel { get; init; } = string.Empty;

    /// <summary>Gets the kind of document.</summary>
    public string DocumentCategory { get; init; } = string.Empty;

    /// <summary>Gets how the fields were found.</summary>
    public string? ExtractionMethod { get; init; }

    /// <summary>Gets the engine that read the document.</summary>
    public string? OcrProviderUsed { get; init; }

    /// <summary>Gets the confidence of the reading, from 0 to 100.</summary>
    public decimal OverallConfidenceScore { get; init; }

    /// <summary>Gets the language model tokens used.</summary>
    public int LlmTokensUsed { get; init; }

    /// <summary>Gets the supplier found or chosen.</summary>
    public Guid? VendorId { get; init; }

    /// <summary>Gets why the reading failed.</summary>
    public string? FailureReason { get; init; }

    /// <summary>Gets who confirmed the document.</summary>
    public Guid? ConfirmedByUserId { get; init; }

    /// <summary>Gets when the document was confirmed.</summary>
    public DateTime? ConfirmedAt { get; init; }

    /// <summary>Gets the kind of record the confirmation created.</summary>
    public string? ResultingEntityType { get; init; }

    /// <summary>Gets the record the confirmation created.</summary>
    public Guid? ResultingEntityId { get; init; }

    /// <summary>Gets when the job was created.</summary>
    public DateTime? CreatedAt { get; init; }
}
