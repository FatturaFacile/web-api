// <copyright file="AssociationMinutes.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Associations;

/// <summary>The minutes of a meeting.</summary>
public sealed class AssociationMinutes : BaseEnterpriseEntity, ITenantEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the meeting.</summary>
    public Guid MeetingId { get; set; }

    /// <summary>Gets or sets the status: draft or approved.</summary>
    public string Status { get; set; } = "draft";

    /// <summary>Gets or sets the title.</summary>
    public string Title { get; set; } = string.Empty;

    /// <summary>Gets or sets the encrypted text.</summary>
    public string BodyProtected { get; set; } = string.Empty;

    /// <summary>Gets or sets the number given on approval.</summary>
    public string? Number { get; set; }

    /// <summary>Gets or sets the year of the number.</summary>
    public int? FiscalYear { get; set; }

    /// <summary>Gets or sets the sequence inside the year.</summary>
    public int? SequentialNumber { get; set; }

    /// <summary>Gets or sets the hash of the approved text.</summary>
    public string? ContentHash { get; set; }

    /// <summary>Gets or sets when the minutes were approved.</summary>
    public DateTime? ApprovedAt { get; set; }

    /// <summary>Gets or sets who approved the minutes.</summary>
    public Guid? ApprovedBy { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
