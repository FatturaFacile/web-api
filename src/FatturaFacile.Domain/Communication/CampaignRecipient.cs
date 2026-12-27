// <copyright file="CampaignRecipient.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Communication;

/// <summary>One line of the send log of a campaign (table "comm_campaign_recipients").</summary>
public sealed class CampaignRecipient : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>Gets the owning tenant.</summary>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the campaign.</summary>
    public Guid CampaignId { get; set; }

    /// <summary>Gets or sets the contact.</summary>
    public Guid? ContactId { get; set; }

    /// <summary>Gets or sets the lead; always empty while leads are contacts.</summary>
    public Guid? LeadId { get; set; }

    /// <summary>Gets or sets the address used.</summary>
    public string? Address { get; set; }

    /// <summary>Gets or sets the outcome.</summary>
    public string Status { get; set; } = CampaignRecipientStatuses.Pending;

    /// <summary>Gets or sets why nothing was sent.</summary>
    public string? SuppressionReason { get; set; }

    /// <summary>Gets or sets the delivery attempt.</summary>
    public Guid? DeliveryLogId { get; set; }

    /// <summary>Gets or sets why it failed.</summary>
    public string? Error { get; set; }

    /// <summary>Gets or sets when it was sent.</summary>
    public DateTime? SentAt { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
