// <copyright file="CrmLeadSource.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Crm;

/// <summary>Where leads come from (table "crm_lead_sources").</summary>
public sealed class CrmLeadSource : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>Gets the owning tenant.</summary>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the code.</summary>
    public string Code { get; set; } = string.Empty;

    /// <summary>Gets or sets the name.</summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>Gets or sets a value indicating whether the record has the "is active" flag.</summary>
    public bool IsActive { get; set; } = true;

    /// <summary>Gets or sets the kind of source, one of <see cref="CrmLeadSourceTypes"/>.</summary>
    public string Type { get; set; } = CrmLeadSourceTypes.WebForm;

    /// <summary>Gets or sets the SHA-256 of the browser API key.</summary>
    public string? ApiKeyHash { get; set; }

    /// <summary>Gets or sets the first characters of the API key.</summary>
    public string? ApiKeyPrefix { get; set; }

    /// <summary>Gets or sets the protected signing secret.</summary>
    public string? WebhookSecret { get; set; }

    /// <summary>Gets or sets the origins browser forms may post from, as a JSON array.</summary>
    public string? AllowedOrigins { get; set; }

    /// <summary>Gets or sets the mapping of sender fields to lead fields, as a JSON object.</summary>
    public string? FieldMapping { get; set; }

    /// <summary>Gets or sets the product line of leads that name none.</summary>
    public string? DefaultProductLine { get; set; }

    /// <summary>Gets or sets the last delivery.</summary>
    public DateTime? LastReceivedAt { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
