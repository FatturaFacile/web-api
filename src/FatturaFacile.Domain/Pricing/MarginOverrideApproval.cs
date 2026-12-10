// <copyright file="MarginOverrideApproval.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Catalog;
using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Pricing;

/// <summary>
/// A supervisor's authorization of a below-threshold document (table "margin_override_approvals").
/// </summary>
/// <param name="documentType">The document type (see <see cref="MarginDocumentTypes"/>).</param>
/// <param name="documentId">The document.</param>
/// <param name="calculatedMarginPercent">The lowest margin of the document when it was approved.</param>
/// <param name="thresholdPercent">The minimum margin it fell below.</param>
/// <param name="approvedByUserId">The approving user.</param>
/// <param name="approvedAt">The approval time (UTC).</param>
public sealed class MarginOverrideApproval(string documentType, Guid documentId, decimal calculatedMarginPercent, decimal thresholdPercent, Guid approvedByUserId, DateTime approvedAt) : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>The maximum length of the notes.</summary>
    public const int NotesMaxLength = 2000;

    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets the document type.</summary>
    public string DocumentType { get; } = MarginDocumentTypes.IsValid(documentType)
        ? documentType
        : throw new ArgumentOutOfRangeException(nameof(documentType), documentType, "Unknown margin document type.");

    /// <summary>Gets the document.</summary>
    public Guid DocumentId { get; } = documentId;

    /// <summary>Gets the margin the document had when it was approved.</summary>
    public decimal CalculatedMarginPercent { get; } = calculatedMarginPercent;

    /// <summary>Gets the minimum margin the document fell below.</summary>
    public decimal ThresholdPercent { get; } = thresholdPercent;

    /// <summary>Gets the approving user.</summary>
    public Guid ApprovedByUserId { get; } = approvedByUserId;

    /// <summary>Gets the approval time (UTC).</summary>
    public DateTime ApprovedAt { get; } = approvedAt;

    /// <summary>Gets the notes.</summary>
    public string? Notes { get; private set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <summary>
    /// Sets the notes of the approval.
    /// </summary>
    /// <param name="notes">The notes, or <see langword="null"/>.</param>
    public void SetNotes(string? notes) => Notes = CatalogText.Optional(notes, NotesMaxLength, nameof(notes));
}
