// <copyright file="SupplierOriginDocument.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.SupplierCatalogs;

/// <summary>A proof of preferential origin.</summary>
public sealed class SupplierOriginDocument : BaseEnterpriseEntity, ITenantEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the supplier id.</summary>
    public Guid SupplierId { get; set; }

    /// <summary>Gets or sets the document type.</summary>
    public string DocumentType { get; set; } = CatalogVocabulary.DocumentEur1;

    /// <summary>Gets or sets the number.</summary>
    public string Number { get; set; } = string.Empty;

    /// <summary>Gets or sets the issue date.</summary>
    public DateOnly IssueDate { get; set; }

    /// <summary>Gets or sets the valid until.</summary>
    public DateOnly? ValidUntil { get; set; }

    /// <summary>Gets or sets the issuing authority.</summary>
    public string? IssuingAuthority { get; set; }

    /// <summary>Gets or sets the agreement code.</summary>
    public string? AgreementCode { get; set; }

    /// <summary>Gets or sets the status.</summary>
    public string Status { get; set; } = CatalogVocabulary.DocumentActive;

    /// <summary>Gets or sets the file path.</summary>
    public string? FilePath { get; set; }

    /// <summary>Gets or sets the file name.</summary>
    public string? FileName { get; set; }

    /// <summary>Gets or sets the file mime.</summary>
    public string? FileMime { get; set; }

    /// <summary>Gets or sets the notes.</summary>
    public string? Notes { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
