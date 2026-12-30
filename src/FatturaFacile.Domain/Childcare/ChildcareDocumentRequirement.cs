// <copyright file="ChildcareDocumentRequirement.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Childcare;

/// <summary>A form every child must return (table "cc_document_requirements").</summary>
public sealed class ChildcareDocumentRequirement : BaseEnterpriseEntity, ITenantEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the name.</summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>Gets or sets a value indicating whether a guardian has to sign it.</summary>
    public bool RequiresSignature { get; set; }

    /// <summary>Gets or sets a value indicating whether it is mandatory.</summary>
    public bool IsMandatory { get; set; } = true;

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
