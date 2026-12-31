// <copyright file="DocumentPrintTemplate.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.CustomFields;

/// <summary>The print template chosen for one document. Clearing the choice keeps the row with no template.</summary>
public sealed class DocumentPrintTemplate : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>Gets the company.</summary>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the document type.</summary>
    public string DocumentType { get; set; } = string.Empty;

    /// <summary>Gets or sets the document.</summary>
    public Guid DocumentId { get; set; }

    /// <summary>Gets or sets the chosen template.</summary>
    public Guid? PrintTemplateId { get; set; }

    /// <summary>Assigns the tenant.</summary>
    /// <param name="tenantId">The tenant.</param>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
