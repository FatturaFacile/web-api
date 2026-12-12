// <copyright file="RmaLinkedDocument.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Catalog;
using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.RmaEngine;

/// <summary>
/// A document or movement an RMA generated (Laravel "RmaLinkedDocument", table "rma_engine_linked_documents"): the return label, a credit
/// note, a replacement order, a stock movement and so on, so the workbench can navigate to it.
/// </summary>
/// <param name="rmaId">The return.</param>
/// <param name="documentType">The type of the document (see <see cref="RmaEngineDocumentTypes"/>).</param>
/// <param name="reference">The reference of the document.</param>
/// <param name="meta">The details of the document, as JSON.</param>
public sealed class RmaLinkedDocument(Guid rmaId, string documentType, string? reference, string? meta) : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>The maximum length of the reference.</summary>
    public const int ReferenceMaxLength = 100;

    /// <summary>Gets the tenant.</summary>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets the return.</summary>
    public Guid RmaId { get; } = rmaId;

    /// <summary>Gets the line of the return the document belongs to.</summary>
    public Guid? RmaLineId { get; private set; }

    /// <summary>Gets the type of the document.</summary>
    public string DocumentType { get; } = CatalogText.Required(documentType, RmaEngineDocumentTypes.MaxLength, nameof(documentType));

    /// <summary>Gets the identifier of the document.</summary>
    public Guid? DocumentId { get; private set; }

    /// <summary>Gets the reference of the document.</summary>
    public string? Reference { get; } = CatalogText.Optional(reference, ReferenceMaxLength, nameof(reference));

    /// <summary>Gets the amount of the document.</summary>
    public decimal? Amount { get; private set; }

    /// <summary>Gets the details of the document, as JSON.</summary>
    public string? Meta { get; } = meta;

    /// <summary>
    /// Assigns the tenant.
    /// </summary>
    /// <param name="tenantId">The tenant.</param>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <summary>
    /// Links the document to a line, an identifier and an amount.
    /// </summary>
    /// <param name="lineId">The line of the return.</param>
    /// <param name="documentId">The identifier of the document.</param>
    /// <param name="amount">The amount.</param>
    public void Link(Guid? lineId, Guid? documentId, decimal? amount)
    {
        RmaLineId = lineId;
        DocumentId = documentId;
        Amount = amount;
    }
}
