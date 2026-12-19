// <copyright file="DmsApprovalTemplate.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.DocumentManagement;

/// <summary>An approval route a document can be sent through.</summary>
public sealed class DmsApprovalTemplate : BaseEnterpriseEntity, ITenantEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the name.</summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>Gets or sets the type of document the route is meant for.</summary>
    public string? DocumentType { get; set; }

    /// <summary>Gets or sets a value indicating whether the route can start a request.</summary>
    public bool IsActive { get; set; } = true;

    /// <summary>Sets the company that owns the row.</summary>
    /// <param name="tenantId">The company.</param>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
