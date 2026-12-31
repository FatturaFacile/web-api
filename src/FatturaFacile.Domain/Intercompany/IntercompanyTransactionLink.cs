// <copyright file="IntercompanyTransactionLink.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Intercompany;

/// <summary>
/// Ties a sales document of one entity to its mirror, a supplier document of another entity.
/// </summary>
public sealed class IntercompanyTransactionLink : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>The longest stored error message.</summary>
    public const int ErrorMaxLength = 480;

    /// <summary>Gets the tenant that owns the group.</summary>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the consolidation group.</summary>
    public Guid GroupId { get; set; }

    /// <summary>Gets or sets the identifier shared by the two documents.</summary>
    public Guid PairId { get; set; }

    /// <summary>Gets or sets the key that stops a document being linked twice.</summary>
    public string IdempotencyKey { get; set; } = string.Empty;

    /// <summary>Gets or sets the document type.</summary>
    public string DocumentType { get; set; } = IntercompanyVocabulary.Invoice;

    /// <summary>Gets or sets the issuing entity.</summary>
    public Guid SourceTenantId { get; set; }

    /// <summary>Gets or sets the issued document.</summary>
    public Guid SourceDocumentId { get; set; }

    /// <summary>Gets or sets the number of the issued document.</summary>
    public string SourceDocumentNumber { get; set; } = string.Empty;

    /// <summary>Gets or sets the receiving entity.</summary>
    public Guid MirrorTenantId { get; set; }

    /// <summary>Gets or sets the mirror document.</summary>
    public Guid? MirrorDocumentId { get; set; }

    /// <summary>Gets or sets the number of the mirror document.</summary>
    public string? MirrorDocumentNumber { get; set; }

    /// <summary>Gets or sets the state of the mirror: draft or confirmed.</summary>
    public string? MirrorStatus { get; set; }

    /// <summary>Gets or sets the status of the link.</summary>
    public string Status { get; set; } = IntercompanyVocabulary.Pending;

    /// <summary>Gets or sets the currency.</summary>
    public string Currency { get; set; } = string.Empty;

    /// <summary>Gets or sets the net amount.</summary>
    public decimal NetAmount { get; set; }

    /// <summary>Gets or sets the tax amount.</summary>
    public decimal TaxAmount { get; set; }

    /// <summary>Gets or sets the gross amount.</summary>
    public decimal GrossAmount { get; set; }

    /// <summary>Gets or sets the payment status.</summary>
    public string PaymentStatus { get; set; } = IntercompanyVocabulary.Unpaid;

    /// <summary>Gets or sets the paid amount carried to the mirror.</summary>
    public decimal SyncedPaidAmount { get; set; }

    /// <summary>Gets or sets the paid amount that could not be carried.</summary>
    public decimal PaidVariance { get; set; }

    /// <summary>Gets or sets the date of the issued document.</summary>
    public DateOnly DocumentDate { get; set; }

    /// <summary>Gets or sets why the mirror failed.</summary>
    public string? ErrorMessage { get; set; }

    /// <summary>Gets or sets the version, raised by every change of state.</summary>
    public int Version { get; set; } = 1;

    /// <inheritdoc />
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
