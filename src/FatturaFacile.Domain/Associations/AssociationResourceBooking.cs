// <copyright file="AssociationResourceBooking.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Associations;

/// <summary>A period of a resource; confirmed bookings of a resource never overlap.</summary>
public sealed class AssociationResourceBooking : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>The status of a live booking.</summary>
    public const string ConfirmedStatus = "confirmed";

    /// <summary>The status of a cancelled booking.</summary>
    public const string CancelledStatus = "cancelled";

    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the resource.</summary>
    public Guid ResourceId { get; set; }

    /// <summary>Gets or sets the member.</summary>
    public Guid? MemberId { get; set; }

    /// <summary>Gets or sets the course.</summary>
    public Guid? CourseId { get; set; }

    /// <summary>Gets or sets the title.</summary>
    public string? Title { get; set; }

    /// <summary>Gets or sets the start, UTC.</summary>
    public DateTime StartsAt { get; set; }

    /// <summary>Gets or sets the end, UTC.</summary>
    public DateTime EndsAt { get; set; }

    /// <summary>Gets or sets the status.</summary>
    public string Status { get; set; } = ConfirmedStatus;

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
