// <copyright file="SupplierOriginDocumentItem.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.SupplierCatalogs;

/// <summary>Limits a proof of origin to an article.</summary>
public sealed class SupplierOriginDocumentItem : BaseEnterpriseEntity, ITenantEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the document id.</summary>
    public Guid DocumentId { get; set; }

    /// <summary>Gets or sets the item id.</summary>
    public Guid ItemId { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
