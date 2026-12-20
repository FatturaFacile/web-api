// <copyright file="OcrExtractionJob.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.OcrExtraction;

/// <summary>The reading of one document of the document manager and the review of what was read.</summary>
public sealed class OcrExtractionJob : BaseEnterpriseEntity, ITenantEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the document of the document manager that is read.</summary>
    public Guid DmsDocumentId { get; set; }

    /// <summary>Gets or sets the state, see <see cref="OcrJobStatuses"/>.</summary>
    public string Status { get; set; } = OcrJobStatuses.Queued;

    /// <summary>Gets or sets where the document came from, see <see cref="OcrSourceChannels"/>.</summary>
    public string SourceChannel { get; set; } = OcrSourceChannels.Web;

    /// <summary>Gets or sets the kind of document, see <see cref="OcrDocumentCategories"/>.</summary>
    public string DocumentCategory { get; set; } = OcrDocumentCategories.SupplierInvoice;

    /// <summary>Gets or sets how the fields were found, see <see cref="OcrExtractionMethods"/>.</summary>
    public string? ExtractionMethod { get; set; }

    /// <summary>Gets or sets the engine that read the document, see <see cref="OcrProviders"/>.</summary>
    public string? OcrProviderUsed { get; set; }

    /// <summary>Gets or sets the confidence of the reading, from 0 to 100.</summary>
    public decimal OverallConfidenceScore { get; set; }

    /// <summary>Gets or sets the language model tokens the engine used.</summary>
    public int LlmTokensUsed { get; set; }

    /// <summary>Gets or sets the supplier found or chosen.</summary>
    public Guid? VendorId { get; set; }

    /// <summary>Gets or sets why the reading failed.</summary>
    public string? FailureReason { get; set; }

    /// <summary>Gets or sets who confirmed the document.</summary>
    public Guid? ConfirmedByUserId { get; set; }

    /// <summary>Gets or sets when the document was confirmed.</summary>
    public DateTime? ConfirmedAt { get; set; }

    /// <summary>Gets or sets the kind of record the confirmation created.</summary>
    public string? ResultingEntityType { get; set; }

    /// <summary>Gets or sets the record the confirmation created.</summary>
    public Guid? ResultingEntityId { get; set; }

    /// <summary>Gets or sets why the document was rejected.</summary>
    public string? RejectionReason { get; set; }

    /// <summary>Gets or sets the JSON of what the engine read.</summary>
    public string ExtractedJson { get; set; } = "{}";

    /// <summary>Gets or sets the JSON of the review that was saved without confirming.</summary>
    public string? DraftJson { get; set; }

    /// <summary>Gets or sets the JSON of the confirmed review.</summary>
    public string? ReviewedJson { get; set; }

    /// <summary>Gets or sets the reference the device gave to a capture; a capture is stored once per reference.</summary>
    public string? ClientReference { get; set; }

    /// <summary>Gets or sets the device that took the picture.</summary>
    public string? Device { get; set; }

    /// <summary>Gets or sets when the picture was taken.</summary>
    public DateTime? CapturedAt { get; set; }

    /// <summary>Gets or sets what identifies the source: the message and the position of an attachment of an e-mail.</summary>
    public string? SourceReference { get; set; }

    /// <summary>Gets or sets the sender of the e-mail.</summary>
    public string? SenderEmail { get; set; }

    /// <summary>Gets or sets how many times the engines ran.</summary>
    public int Attempts { get; set; }

    /// <summary>Sets the company that owns the row.</summary>
    /// <param name="tenantId">The company.</param>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
