// <copyright file="AssociationMeeting.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Associations;

/// <summary>
/// A meeting of an association body ("assoc_meetings").
/// </summary>
public sealed class AssociationMeeting : BaseEnterpriseEntity, ITenantEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the governing body ("assembly", "board", "other").</summary>
    public string Body { get; set; } = "assembly";

    /// <summary>Gets or sets the optional custom body name.</summary>
    public string? BodyName { get; set; }

    /// <summary>Gets or sets the meeting title.</summary>
    public string Title { get; set; } = string.Empty;

    /// <summary>Gets or sets the optional meeting subject.</summary>
    public string? Subject { get; set; }

    /// <summary>Gets or sets the first-call scheduled timestamp.</summary>
    public DateTime? ScheduledAt { get; set; }

    /// <summary>Gets or sets the second-call scheduled timestamp.</summary>
    public DateTime? SecondCallAt { get; set; }

    /// <summary>Gets or sets the physical location.</summary>
    public string? Location { get; set; }

    /// <summary>Gets or sets the online meeting URL.</summary>
    public string? OnlineUrl { get; set; }

    /// <summary>Gets or sets the status ("draft", "convened", "held", "closed", "cancelled").</summary>
    public string Status { get; set; } = "draft";

    /// <summary>Gets or sets the optional first-call quorum percentage.</summary>
    public decimal? FirstCallQuorumPercent { get; set; }

    /// <summary>Gets or sets the optional second-call quorum percentage.</summary>
    public decimal? SecondCallQuorumPercent { get; set; }

    /// <summary>Gets or sets a value indicating whether proxies are allowed.</summary>
    public bool ProxiesAllowed { get; set; }

    /// <summary>Gets or sets when the meeting was convened.</summary>
    public DateTime? ConvenedAt { get; set; }

    /// <summary>Gets or sets when the meeting was held.</summary>
    public DateTime? HeldAt { get; set; }

    /// <summary>Gets or sets which call the meeting was held on ("first" or "second").</summary>
    public string? HeldOnCall { get; set; }

    /// <summary>Gets or sets when the meeting was closed.</summary>
    public DateTime? ClosedAt { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
