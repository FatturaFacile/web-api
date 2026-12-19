// <copyright file="DmsDocumentLink.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.DocumentManagement;

/// <summary>A link from a document to another record of the company (a contact, an invoice, an RFQ, another document).</summary>
public sealed class DmsDocumentLink : BaseEnterpriseEntity, ITenantEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the linked document.</summary>
    public Guid DocumentId { get; set; }

    /// <summary>Gets or sets the type of the linked record, as named by the link registry.</summary>
    public string LinkableType { get; set; } = string.Empty;

    /// <summary>Gets or sets the linked record.</summary>
    public Guid LinkableId { get; set; }

    /// <summary>Sets the company that owns the row.</summary>
    /// <param name="tenantId">The company.</param>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
