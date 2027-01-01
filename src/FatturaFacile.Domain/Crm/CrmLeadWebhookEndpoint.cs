// <copyright file="CrmLeadWebhookEndpoint.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Crm;

/// <summary>A public web-to-lead address, addressed by its token and authenticated by its secret.</summary>
public sealed class CrmLeadWebhookEndpoint : BaseEnterpriseEntity, ITenantEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the name.</summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>Gets or sets the provider.</summary>
    public string Provider { get; set; } = "generic";

    /// <summary>Gets or sets the public token of the address.</summary>
    public string Token { get; set; } = string.Empty;

    /// <summary>Gets or sets the protected secret.</summary>
    public string Secret { get; set; } = string.Empty;

    /// <summary>Gets or sets the source the captured leads are filed under.</summary>
    public Guid? LeadSourceId { get; set; }

    /// <summary>Gets or sets the treatment of duplicates: "merge", "notify" or "create".</summary>
    public string DuplicateStrategy { get; set; } = "notify";

    /// <summary>Gets or sets the mapping of provider fields to lead fields as a JSON object.</summary>
    public string? FieldMap { get; set; }

    /// <summary>Gets or sets a value indicating whether deliveries are accepted.</summary>
    public bool IsActive { get; set; } = true;

    /// <summary>Gets or sets the number of accepted deliveries.</summary>
    public int ReceivedCount { get; set; }

    /// <summary>Gets or sets the last accepted delivery.</summary>
    public DateTime? LastReceivedAt { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
