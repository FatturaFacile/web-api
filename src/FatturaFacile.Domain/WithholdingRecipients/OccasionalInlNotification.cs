// <copyright file="OccasionalInlNotification.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.WithholdingRecipients;

/// <summary>The preventive communication of occasional work to the labour inspectorate ("fiscal_occasional_inl_notifications").</summary>
public sealed class OccasionalInlNotification : BaseEnterpriseEntity, ITenantEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the recipient.</summary>
    public Guid RecipientProfileId { get; set; }

    /// <summary>Gets or sets the status, see <see cref="InlNotificationStatuses"/>.</summary>
    public string Status { get; set; } = InlNotificationStatuses.Draft;

    /// <summary>Gets or sets the first day of work.</summary>
    public DateOnly WorkStartDate { get; set; }

    /// <summary>Gets or sets the last day of work.</summary>
    public DateOnly WorkEndDate { get; set; }

    /// <summary>Gets or sets the activity.</summary>
    public string ActivityDescription { get; set; } = string.Empty;

    /// <summary>Gets or sets the place of work.</summary>
    public string? WorkPlace { get; set; }

    /// <summary>Gets or sets the estimated compensation.</summary>
    public decimal EstimatedCompensation { get; set; }

    /// <summary>Gets or sets the moment it was sent.</summary>
    public DateTime? SentAt { get; set; }

    /// <summary>Gets or sets the protocol reference.</summary>
    public string? ProtocolReference { get; set; }

    /// <summary>Gets or sets the structured content as JSON.</summary>
    public string? Payload { get; set; }

    /// <summary>Gets or sets the XML document.</summary>
    public string? Xml { get; set; }

    /// <summary>Sets the company that owns the row.</summary>
    /// <param name="tenantId">The company.</param>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
