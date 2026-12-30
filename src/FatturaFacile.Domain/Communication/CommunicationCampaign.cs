// <copyright file="CommunicationCampaign.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Communication;

/// <summary>A one-to-many message on one channel to the members of a CRM segment or of its own recipient list (table "comm_campaigns").</summary>
public sealed class CommunicationCampaign : BaseEnterpriseEntity, ITenantEntity, IOptimisticallyLocked
{
    /// <summary>Gets the owning tenant.</summary>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets the version that stops two senders from starting the same campaign.</summary>
    public int LockVersion { get; }

    /// <summary>Gets or sets the name.</summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>Gets or sets the channel.</summary>
    public string Channel { get; set; } = string.Empty;

    /// <summary>Gets or sets the purpose.</summary>
    public string Purpose { get; set; } = CampaignPurposes.Marketing;

    /// <summary>Gets or sets where the audience comes from, see <see cref="CampaignAudienceSources"/>.</summary>
    public string AudienceSource { get; set; } = CampaignAudienceSources.Segment;

    /// <summary>Gets or sets the segment of the audience.</summary>
    public Guid? SegmentId { get; set; }

    /// <summary>Gets or sets the subject.</summary>
    public string? Subject { get; set; }

    /// <summary>Gets or sets the text.</summary>
    public string Body { get; set; } = string.Empty;

    /// <summary>Gets or sets the state.</summary>
    public string Status { get; set; } = CampaignStatuses.Draft;

    /// <summary>Gets or sets when it is due.</summary>
    public DateTime? ScheduledAt { get; set; }

    /// <summary>Gets or sets when sending started.</summary>
    public DateTime? StartedAt { get; set; }

    /// <summary>Gets or sets when sending ended.</summary>
    public DateTime? CompletedAt { get; set; }

    /// <summary>Gets or sets the number of recipients.</summary>
    public int RecipientsCount { get; set; }

    /// <summary>Gets or sets the number sent.</summary>
    public int SentCount { get; set; }

    /// <summary>Gets or sets the number failed.</summary>
    public int FailedCount { get; set; }

    /// <summary>Gets or sets the number suppressed.</summary>
    public int SuppressedCount { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
