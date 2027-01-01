// <copyright file="CrmCampaignMember.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Crm;

/// <summary>A contact or lead targeted by a campaign, with its delivery status.</summary>
public sealed class CrmCampaignMember : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>Gets the tenant.</summary>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the campaign.</summary>
    public Guid CampaignId { get; set; }

    /// <summary>Gets or sets the contact.</summary>
    public Guid? ContactId { get; set; }

    /// <summary>Gets or sets the lead.</summary>
    public Guid? LeadId { get; set; }

    /// <summary>Gets or sets the delivery status.</summary>
    public string Status { get; set; } = CrmCampaignMemberStatuses.Planned;

    /// <summary>Gets or sets why the member was not written to.</summary>
    public string? SuppressionReason { get; set; }

    /// <summary>Gets or sets when the message was sent.</summary>
    public DateTime? SentAt { get; set; }

    /// <summary>Gets or sets when the member was added.</summary>
    public DateTime FirstAssociatedAt { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
